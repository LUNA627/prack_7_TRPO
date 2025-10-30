using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Media.TextFormatting;

namespace prack_7_TRPO
{
    class WorkWithData
    {


        private Dictionary<int, Doctor> _doctors = new Dictionary<int, Doctor>();

        public WorkWithData()
        {
            LoadAllDoctors();
        }

        // Сохранение в файл
        public void SaveDoctorInFile(Doctor doctor)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"D_{doctor.Id}.json");

            var po = new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string json = JsonSerializer.Serialize(doctor, po);
            File.WriteAllText(filePath, json);

            _doctors[doctor.Id] = doctor;
        }


        // Загрузка всех пользователей из файла
        private void LoadAllDoctors()
        {
            _doctors.Clear();

            string[] files = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "D_*.json");
          


            foreach (var file in files)
            {
                string json = File.ReadAllText(file);
                var doctor = JsonSerializer.Deserialize<Doctor>(json);

                if (doctor != null)
                {
                    _doctors[doctor.Id] = doctor;
                }
            }
        }

        public bool IsValidData(int id, string pass)
        {
            return _doctors.TryGetValue(id, out Doctor doctor) && doctor.Password.Trim() == pass.Trim();
        }


        public Doctor DoctorById(int id)
        {
            return _doctors.GetValueOrDefault(id);
        }










      /*  public string GetDebugInfo()
        {

            if (_doctors.Count == 0)
                return "Нет загруженных врачей";

            var info = new System.Text.StringBuilder();
            info.AppendLine($"Загружено врачей: {_doctors.Count}");
            foreach (var kvp in _doctors)
            {
                info.AppendLine($"ID: {kvp.Key}, Пароль: '{kvp.Value.Password}'");
            }
            return info.ToString();
        }*/
    }
}
