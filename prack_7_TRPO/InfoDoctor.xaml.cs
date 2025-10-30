using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace prack_7_TRPO
{
    /// <summary>
    /// Логика взаимодействия для InfoDoctor.xaml
    /// </summary>
    public partial class InfoDoctor : Window
    {
        public InfoDoctor(Doctor doctor)
        {
            InitializeComponent();

            NameBox.Text = doctor.Name;
            LastNameBox.Text = doctor.LastName;
            MiddleNameBox.Text = doctor.MiddleName;
            SpecialisationBox.Text = doctor.Specialisation;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            new EnterPorm().Show();
        }
    }
}
