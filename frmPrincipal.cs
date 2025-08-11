using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ObjectQuery = System.Management.ObjectQuery;


namespace HabilitadorSistema
{
    public partial class frmPrincipal : Form
    {
        //string oTOKEN_PC = "";
        string MEMORIA = "";
        string CPU = "";
        string DISCO = "";
        string SO = "";
        string NomPC = "";

        //ArrayList MacArr;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnHabilitarTerminal_Click(object sender, EventArgs e)
        {          
            btnHabilitarTerminal.Enabled = false;
            Habilitar();
        }

        //public static string GetPhysicalNetworkMacAddress()
        //{
        //    var interfaces = NetworkInterface.GetAllNetworkInterfaces()
        //        .Where(nic => nic.OperationalStatus == OperationalStatus.Up &&
        //                      !nic.Description.Contains("Virtual") &&
        //                      !nic.Description.Contains("Hyper-V") &&
        //                      !nic.Description.Contains("VMware") &&
        //                      !nic.Description.Contains("Pseudo") &&
        //                      nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
        //                      nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
        //                      (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
        //                       nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
        //        .ToList();

        //    // Priorizar Ethernet sobre Wi-Fi y excluir USB
        //    var physicalNic = interfaces.FirstOrDefault(nic =>
        //        !nic.Description.ToLower().Contains("usb") &&
        //        nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
        //    ?? interfaces.FirstOrDefault();

        //    var macSG = physicalNic?.GetPhysicalAddress().ToString() ?? "No encontrada";

        //    string text = string.Join("", macSG.Split(new char[] { '-', ' ' }, StringSplitOptions.RemoveEmptyEntries));

        //    string resultado = "";
        //    for (int i = 0; i < text.Length; i++)
        //    {
        //        resultado += text[i];
        //        // Después de cada dos caracteres, insertar un guion
        //        if ((i + 1) % 2 == 0 && i != text.Length - 1)
        //        {
        //            resultado += "-";
        //        }
        //    }

        //    return resultado;
        //}

        public static string GetPhysicalNetworkMacAddress()
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(nic =>
                    nic.OperationalStatus == OperationalStatus.Up &&
                    !nic.Description.Contains("Virtual") &&
                    !nic.Description.Contains("Hyper-V") &&
                    !nic.Description.Contains("VMware") &&
                    !nic.Description.Contains("Pseudo") &&
                    nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                    (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                     nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                .Where(nic => nic.GetIPProperties().GatewayAddresses.Count > 0) // sólo con gateway
                .ToList();

            // Priorizar Ethernet física sin USB
            var physicalNic = interfaces.FirstOrDefault(nic =>
                !nic.Description.ToLower().Contains("usb") &&
                nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
            ?? interfaces.FirstOrDefault();

            if (physicalNic == null)
                return "No encontrada";

            var mac = physicalNic.GetPhysicalAddress().ToString();

            // Formatear con guiones XX-XX-XX-XX-XX-XX
            return string.Join("-", Enumerable.Range(0, mac.Length / 2)
                .Select(i => mac.Substring(i * 2, 2)));
        }



        #region De la librería

        public static string GetTokenMACSHA256()
        {
            string text = GetPhysicalNetworkMacAddress().ToString();
            string[] array = text.Split('-');
            string text2 = "";
            string[] array2 = array;
            foreach (string hexadecimal in array2)
            {
                text2 = text2.ToString() + hexadecimalDecimal(hexadecimal);
            }

            SHA256 sHA = SHA256.Create();
            ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
            byte[] array3 = null;
            StringBuilder stringBuilder = new StringBuilder();
            array3 = sHA.ComputeHash(aSCIIEncoding.GetBytes(text2));
            for (int j = 0; j < array3.Length; j++)
            {
                stringBuilder.AppendFormat("{0:x2}", array3[j]);
            }

            return stringBuilder.ToString();
        }

        //public static ArrayList getMacAddress()
        //{
        //    int num = 0;
        //    ArrayList arrayList = new ArrayList();
        //    NetworkInterface[] array = null;
        //    array = NetworkInterface.GetAllNetworkInterfaces();
        //    if (array != null && array.Length != 0)
        //    {
        //        NetworkInterface[] array2 = array;
        //        foreach (NetworkInterface networkInterface in array2)
        //        {
        //            PhysicalAddress physicalAddress = networkInterface.GetPhysicalAddress();
        //            byte[] addressBytes = physicalAddress.GetAddressBytes();
        //            string text = string.Empty;
        //            for (num = 0; num < addressBytes.Length; num++)
        //            {
        //                text += addressBytes[num].ToString("X2");
        //                if (num != addressBytes.Length - 1)
        //                {
        //                    text += "-";
        //                }
        //            }

        //            arrayList.Add(text);
        //        }
        //    }

        //    return arrayList;
        //}

        private static int hexadecimalDecimal(string hexadecimal)
        {
            int num = 0;
            int num2 = 0;
            int num3 = hexadecimal.Length - 1;
            while (num2 < hexadecimal.Length)
            {
                if (hexadecimal[num2] >= '0' && hexadecimal[num2] <= '9')
                {
                    num += (int)Math.Pow(16.0, num3) * Convert.ToInt32(hexadecimal[num2].ToString() ?? "");
                }
                else
                {
                    if (hexadecimal[num2] < 'A' || hexadecimal[num2] > 'F')
                    {
                        return -1;
                    }

                    num += (int)Math.Pow(16.0, num3) * Convert.ToInt32((hexadecimal[num2] - 65 + 10).ToString() ?? "");
                }

                num2++;
                num3--;
            }

            return num;
        }

        #endregion

        private void Habilitar()
        {
            //Obtiene el TOKEN PC
            string oTOKEN_PC = GetTokenMACSHA256();

            lstLog.Items.Add("TokenPc: "+oTOKEN_PC);
           
            //Obtiene la Mac
            string MAC = GetPhysicalNetworkMacAddress().ToString();//getMacAddress();
           
            lstLog.Items.Add("MAC: "+MAC);
     
            //Obtiene la RAM
            double RAM = 0;
            ObjectQuery wql = new ObjectQuery("SELECT * FROM Win32_OperatingSystem");
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(wql);
            ManagementObjectCollection results = searcher.Get();

            foreach (ManagementObject os in searcher.Get())
            {
                // Obtener propiedades específicas del sistema operativo
                string caption = os["Caption"].ToString();           // Nombre completo del SO
                string version = os["Version"].ToString();           // Versión del SO
                string architecture = os["OSArchitecture"].ToString(); // Arquitectura del SO (32-bit o 64-bit)
                SO = caption + " - " + version + " - " + architecture;
            }

            foreach (ManagementObject result in results)
            {
                RAM = Math.Floor(Convert.ToDouble(result["TotalVisibleMemorySize"]) / 976562.5);
                MEMORIA = RAM.ToString() + "GB";
                lstLog.Items.Add("RAM: "+MEMORIA);
            }

            //Obtiene el nro. del disco
            DriveInfo[] allDrives = DriveInfo.GetDrives();

            foreach (DriveInfo d in allDrives)
            {
                var disks = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");

                string disco = "";
                foreach (ManagementObject disk in disks.Get())
                {
                    var num = disk["Model"];
                    var id = disk["Size"];
                    var nom = disk["Name"];
                    var desc = disk["Description"];
                    disco = disk["Model"].ToString();
                }

                if (d.Name == "C:\\")
                {
                    DISCO = disco;
                    lstLog.Items.Add("DISCO: "+DISCO);
                }
            }

            //Obtiene el PROCESADOR
            String path1 = "HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0";
            RegistryKey key = Registry.LocalMachine.OpenSubKey(path1);
            String processor = key.GetValue("ProcessorNameString").ToString();

            CPU = processor.Replace(" ", "_");
            lstLog.Items.Add("CPU: "+CPU);

            lstLog.Items.Add("SO: "+SO);
            NomPC = Environment.MachineName;
            lstLog.Items.Add("NomPC: " + NomPC);

            try
            {
                string URL="";
                if (rbtAzure.Checked)
                {
                     URL = "https://erponlinetest.azurewebsites.net/Account/HabilitarTerminal?sha256=" + oTOKEN_PC + "&Memoria=" + MEMORIA + "&CPU=" + CPU + "&Disco=" + DISCO + "&SO=" + SO + "&MAC=" + MAC + "&NomPC=" + NomPC;
                }
                if (rbtAzureProd.Checked)
                {
                    URL = "https://erponlineprod.azurewebsites.net/Account/HabilitarTerminal?sha256=" + oTOKEN_PC + "&Memoria=" + MEMORIA + "&CPU=" + CPU + "&Disco=" + DISCO + "&SO=" + SO + "&MAC=" + MAC + "&NomPC=" + NomPC;
                }
                if (rbtSucursales.Checked)
                {
                    URL = "https://sigeco.palmares.ar/Account/HabilitarTerminal?sha256=" + oTOKEN_PC + "&Memoria=" + MEMORIA + "&CPU=" + CPU + "&Disco=" + DISCO + "&SO=" + SO + "&MAC=" + MAC + "&NomPC=" + NomPC;
                }
                if (rbtLocalTest.Checked)
                {
                    URL = "http://localhost:7494/Account/HabilitarTerminal?sha256=" + oTOKEN_PC + "&Memoria=" + MEMORIA + "&CPU=" + CPU + "&Disco=" + DISCO + "&SO=" + SO + "&MAC=" + MAC + "&NomPC=" + NomPC;
                }
                if (rbtNicoLan.Checked)
                {
                    URL = "http://172.50.1.205/Account/HabilitarTerminal?sha256=" + oTOKEN_PC + "&Memoria=" + MEMORIA + "&CPU=" + CPU + "&Disco=" + DISCO + "&SO=" + SO + "&MAC=" + MAC + "&NomPC=" + NomPC;
                }
               
                //string sha256,string Memoria, string CPU, string Disco, string SO

                System.Diagnostics.Process.Start(URL);
            }
            catch (Win32Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
     
        private void lstLog_SelectedIndexChanged(object sender, EventArgs e)
        {
            string texto= lstLog.SelectedItem.ToString();
            texto = texto.Replace("_", " ");
            textBox1.Text = texto;
        }

        private void chkAdmin_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAdmin.Checked)
            {
                gbxContrasenia.Visible = true;
                txtContrasenia.Focus();
            }
            else
            {
                gbxContrasenia.Visible = false;
                rbtAzure.Visible = false;
                rbtLocalTest.Visible = false;
                rbtNicoLan.Visible = false;
                rbtSucursales.Visible = false;
            }
        }

        private void txtContrasenia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                if (txtContrasenia.Text == "mmln")
                {
                    btnHabilitarTerminal.Enabled = true;
                    gbxContrasenia.Visible = false;
                    txtContrasenia.Text = "";
                    rbtAzure.Visible = true;    
                    rbtLocalTest.Visible = true;
                    rbtNicoLan.Visible = true;  
                    rbtSucursales.Visible = true;
                }
                else
                {
                    rbtAzure.Visible = false;
                    rbtLocalTest.Visible = false;
                    rbtNicoLan.Visible = false;
                    rbtSucursales.Visible = false;
                    MessageBox.Show("Contraseña incorrecta");
                    txtContrasenia.Text = "";
                    gbxContrasenia.Visible = false;
                    chkAdmin.Checked = false;
                }
            }
        }

    }
}
    
