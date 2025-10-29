using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.IO;


namespace prack_7_TRPO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Doctor DoctorCurrent = new Doctor();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = DoctorCurrent;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is Doctor doctor)
            {
                doctor.Password = PasswordBox.Password;
            }
        }


        private void SaveDoctorToFile(Doctor doctor)
        {
            try
            {

                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"D_{doctor.Id}.json");

                var po = new JsonSerializerOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                string json = JsonSerializer.Serialize(doctor, po);
                File.WriteAllText(filePath, json);
                MessageBox.Show($"Файлы успешно сохранились!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            /*  if (DataContext is Doctor doctor)
              {
                  var po = new JsonSerializerOptions
                  {
                      Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                  };



                  string json = JsonSerializer.Serialize(DoctorCurrent, po);
                  MessageBox.Show(json);
              }*/

            if (DataContext is Doctor doctor)
            {

                Doctor otherDoctor = new Doctor(doctor);

                SaveDoctorToFile(otherDoctor);

            }
        }

    }
}