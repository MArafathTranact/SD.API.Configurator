using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Runtime;
using System.Security.Cryptography;
using System.Xml.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SDAPIConfigurator
{
    public partial class Form1 : Form
    {
        private GraphQLHttpClient _client;
        private CancellationToken CancellationToken;
        private string DecryptedToken = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<SettingsNode> SettingsCollection { get; set; } = [];
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lstSettings.SelectionMode = SelectionMode.One;
            GetConfiguredSettings();
        }

        private void GetConfiguredSettings()
        {
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = "ScaleInfo.config";
            string filePath = Path.Combine(appDirectory, fileName);

            if (File.Exists(fileName))
            {

                XmlSerializer serializer = new XmlSerializer(typeof(ScaleSettingConfiguration));

                using (TextReader reader = new StreamReader(fileName))
                {
                    ScaleSettingConfiguration configInfo =
                        (ScaleSettingConfiguration)serializer.Deserialize(reader);

                    if (configInfo != null)
                    {
                        SettingsCollection.Clear();

                        txtEndPoint.Text = configInfo.EndPoint;
                        txtToken.Text = configInfo.EncryptedToken;

                        DecryptedToken = configInfo.EncryptedToken;

                        SettingsCollection = configInfo.Settings;

                        BindingSource bs = new BindingSource(SettingsCollection, null);
                        lblSettingsTotal.Text = "Total : " + SettingsCollection.Count.ToString();
                        lblSettingsTotal.Visible = true;

                        lstSettings.DataSource = bs;

                        lstSettings.DisplayMember = "name";
                        lstSettings.ValueMember = "id";
                    }

                }
            }



        }

        private async void btnConnectAPI_Click(object sender, EventArgs e)
        {
            CancellationToken = new CancellationToken();
            if (string.IsNullOrEmpty(txtEndPoint.Text) && string.IsNullOrEmpty(txtToken.Text))
            {
                MessageBox.Show("EndPoint and Token is required to connect API");
                return;
            }


            lblSettingsTotal.Visible = false;
            picloading.Visible = true;
            await ConnectSDAPI(CancellationToken);

        }

        private async Task ConnectSDAPI(CancellationToken cancellationToken)
        {
            SettingsCollection.Clear();

            try
            {
                var token = string.Empty;

                if (!string.IsNullOrEmpty(DecryptedToken) && DecryptedToken == txtToken.Text)
                    token = TokenEncryptDecrypt.Decrypt(txtToken.Text);
                else
                    token = txtToken.Text;

                var endPoint = txtEndPoint.Text + "sdinternal/graphql/";
                _client = new GraphQLHttpClient(endPoint, new NewtonsoftJsonSerializer());
                _client.HttpClient.DefaultRequestHeaders.Add("X-api-key", token);
                _client.HttpClient.DefaultRequestHeaders.Add("X-sdinternal-bypass", "SDInternalTesting");

                var searchSettingsText = txtSearchSettings.Text.Split(',').ToList();

                var orConditions = searchSettingsText.Select(id => new
                {
                    name = new
                    {
                        contains = id
                    }
                }).ToArray();




                var request = new GraphQLRequest
                {
                    Query = @"
                    query searchSettings($filter: SettingFilterInput!) {
                                settings (where: $filter) {
                                  nodes {
                                    name
                                    id
                                    description
                                  }
                             }
                            }
                        ",
                    Variables = new
                    {
                        filter = new
                        {
                            and = new object[]
                                 {
                                    new
                                    {
                                        or = orConditions
                                    }
                                }
                        }
                    }
                };

                var response = await _client.SendQueryAsync<dynamic>(request, cancellationToken);

                if (response.Errors != null && response.Errors.Any())
                {
                    picloading.Visible = false;
                    MessageBox.Show($"Error occured in fetching settings information : {response.Errors[0].Message}");

                    return;
                }

                string json = JsonConvert.SerializeObject(response.Data);

                var data = JsonConvert.DeserializeObject<GraphQLResponseData>(json);

                if (data != null && data.settings != null && data.settings.nodes != null)
                {
                    foreach (var setting in data.settings.nodes)
                        SettingsCollection.Add(new SettingsNode { id = setting.id, name = setting.name });


                    BindingSource bs = new BindingSource(SettingsCollection, null);
                    lblSettingsTotal.Text = "Total : " + data.settings.nodes.Count.ToString();
                    lblSettingsTotal.Visible = true;

                    lstSettings.DataSource = bs;

                    lstSettings.DisplayMember = "name";
                    lstSettings.ValueMember = "id";

                }
                picloading.Visible = false;
            }
            catch (Exception ex)
            {
                picloading.Visible = false;
                MessageBox.Show($"{ex.Message}");
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                _client?.Dispose();

                _client = null;
                SettingsCollection.Clear();
                SettingsCollection = null;
                this.Close();
            }
            catch (Exception)
            {
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstSettings.SelectedItem == null || lstSettings.SelectedItems == null)
                {
                    MessageBox.Show("Load or Select settings by provide API end point/token");
                    return;
                }

                var encryptedToken = string.Empty;

                if (!string.IsNullOrEmpty(DecryptedToken) && DecryptedToken == txtToken.Text)
                    encryptedToken = txtToken.Text;
                else
                    encryptedToken = TokenEncryptDecrypt.Encrypt(txtToken.Text);

                var configInfo = new ScaleSettingConfiguration
                {
                    Settings = lstSettings.SelectedItems.Cast<SettingsNode>().ToList(),  // lstSettings.SelectedItems.Cast<SettingsNode>().Select(item => item.id).ToList(), 
                    EndPoint = txtEndPoint.Text,
                    EncryptedToken = encryptedToken,
                };

                string executableDirectory = System.IO.Path.GetDirectoryName(Application.ExecutablePath);

                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string fileName = "ScaleInfo.config";
                string filePath = Path.Combine(appDirectory, fileName);
                XmlSerializer serializer = new XmlSerializer(typeof(ScaleSettingConfiguration));
                using (TextWriter writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, configInfo);
                }

                MessageBox.Show("API and Settings information saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }


    [Serializable]
    public class ScaleSettingConfiguration
    {
        public string EndPoint { get; set; }
        public string EncryptedToken { get; set; }

        public List<SettingsNode> Settings { get; set; }
    }

    public class SettingsNode
    {
        public string id { get; set; }
        public string name { get; set; }

        public string description { get; set; }
    }

    public class Settings
    {
        public List<SettingsNode> nodes { get; set; }
    }

    public class GraphQLResponseData
    {
        public Settings settings { get; set; }
    }

}
