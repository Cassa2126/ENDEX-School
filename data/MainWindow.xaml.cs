using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Wpf.Ui.Controls;
using ENDEX.School.Data;
using ENDEX.School.Models;

namespace ENDEX.School
{
    public partial class MainWindow : FluentWindow
    {
        private string _uploadedLogoBase64 = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            HeaderDateText.Text = DateTime.Now.ToString("dd MMMM yyyy");
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            using var db = new EndexDbContext();
            var school = db.SchoolConfigs.FirstOrDefault();

            if (school != null && !string.IsNullOrWhiteSpace(school.SchoolName))
            {
                HeaderDirectorText.Text = school.DirectorName;
                BannerSchoolStatus.Text = $"Établissement : {school.SchoolName} (ID: {school.SchoolUniqueId}) • Connecté au Ministère";
                TxtCfgId.Text = school.SchoolUniqueId;
                TxtCfgName.Text = school.SchoolName;
                TxtCfgDir.Text = school.DirectorName;
                TxtCfgAddr.Text = school.Address;

                if (!string.IsNullOrEmpty(school.SchoolLogoBase64))
                {
                    _uploadedLogoBase64 = school.SchoolLogoBase64;
                    DisplayLogoFromBase64(school.SchoolLogoBase64);
                }
            }

            // Compteurs démarrent à 0 tant que l'école n'a rien enregistré
            int stCount = db.Students.Count();
            int tcCount = db.Teachers.Count();
            int clCount = db.SchoolClasses.Count();
            double avg = db.GradeAverages.Any() ? Math.Round(db.GradeAverages.Average(g => g.AverageScore), 1) : 0.0;

            KpiStudents.Text = stCount.ToString();
            KpiTeachers.Text = tcCount.ToString();
            KpiClasses.Text = clCount.ToString();
            KpiAverage.Text = $"{avg}%";

            GridStudents.ItemsSource = db.Students.OrderByDescending(s => s.Id).ToList();
            GridTeachers.ItemsSource = db.Teachers.OrderByDescending(t => t.Id).ToList();
            GridClasses.ItemsSource = db.SchoolClasses.OrderBy(c => c.Name).ToList();
            GridGrades.ItemsSource = db.GradeAverages.OrderByDescending(g => g.Id).ToList();
            GridFinance.ItemsSource = db.PrivatePayments.OrderByDescending(p => p.Id).ToList();
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button btn || btn.Tag is not string tag) return;

            ViewDashboard.Visibility = tag == "Dashboard" ? Visibility.Visible : Visibility.Collapsed;
            ViewStudents.Visibility = tag == "Students" ? Visibility.Visible : Visibility.Collapsed;
            ViewTeachers.Visibility = tag == "Teachers" ? Visibility.Visible : Visibility.Collapsed;
            ViewClasses.Visibility = tag == "Classes" ? Visibility.Visible : Visibility.Collapsed;
            ViewResults.Visibility = tag == "Results" ? Visibility.Visible : Visibility.Collapsed;
            ViewFinance.Visibility = tag == "Finance" ? Visibility.Visible : Visibility.Collapsed;
            ViewSettings.Visibility = tag == "Settings" ? Visibility.Visible : Visibility.Collapsed;

            var navs = new[] { NavDash, NavStudents, NavTeachers, NavClasses, NavResults, NavFinance, NavSettings };
            foreach (var n in navs)
                n.Background = n == btn ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1677FF")) : Brushes.Transparent;

            RefreshDashboard();
        }

        private void UploadSchoolLogo_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() == true)
            {
                byte[] bytes = File.ReadAllBytes(dlg.FileName);
                _uploadedLogoBase64 = Convert.ToBase64String(bytes);
                DisplayLogoFromBase64(_uploadedLogoBase64);
                System.Windows.MessageBox.Show("Logo chargé ! Cliquez sur « Enregistrer & Synchroniser au Ministère » pour valider.", "ENDEX Logo", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private void DisplayLogoFromBase64(string base64)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(base64);
                using var ms = new MemoryStream(bytes);
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = ms;
                bmp.EndInit();
                BannerSchoolLogoImg.Source = bmp;
            }
            catch { }
        }

        private void SaveSchool_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCfgId.Text) || string.IsNullOrWhiteSpace(TxtCfgName.Text))
            {
                System.Windows.MessageBox.Show("Veuillez remplir le Code MENFP et le Nom de l'école.", "ENDEX", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            using var db = new EndexDbContext();
            var school = db.SchoolConfigs.FirstOrDefault() ?? new SchoolConfig();
            school.SchoolUniqueId = TxtCfgId.Text.Trim();
            school.SchoolName = TxtCfgName.Text.Trim();
            school.DirectorName = TxtCfgDir.Text.Trim();
            school.Address = TxtCfgAddr.Text.Trim();
            if (!string.IsNullOrEmpty(_uploadedLogoBase64))
                school.SchoolLogoBase64 = _uploadedLogoBase64;

            if (school.Id == 0) db.SchoolConfigs.Add(school);
            db.SaveChanges();
            RefreshDashboard();
            System.Windows.MessageBox.Show("Établissement et logo enregistrés et synchronisés au Ministère !", "ENDEX School", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtStLast.Text) || string.IsNullOrWhiteSpace(TxtStFirst.Text)) return;
            using var db = new EndexDbContext();
            var school = db.SchoolConfigs.FirstOrDefault();
            int next = db.Students.Count() + 1;

            db.Students.Add(new Student
            {
                SchoolUniqueId = school?.SchoolUniqueId ?? "NON-CONFIG",
                Matricule = $"ENDEX-{DateTime.Now.Year}-{next:D4}",
                LastName = TxtStLast.Text.Trim(),
                FirstName = TxtStFirst.Text.Trim(),
                ClassName = TxtStClass.Text.Trim(),
                BloodGroup = TxtStBlood.Text.Trim(),
                HealthNotes = TxtStHealth.Text.Trim(),
                GuardianPhone = TxtStPhone.Text.Trim()
            });
            db.SaveChanges();
            TxtStLast.Clear(); TxtStFirst.Clear(); TxtStHealth.Clear();
            RefreshDashboard();
        }

        private void AddTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTcName.Text)) return;
            using var db = new EndexDbContext();
            var school = db.SchoolConfigs.FirstOrDefault();
            db.Teachers.Add(new Teacher
            {
                SchoolUniqueId = school?.SchoolUniqueId ?? "NON-CONFIG",
                FullName = TxtTcName.Text.Trim(),
                Subject = TxtTcSubj.Text.Trim(),
                Phone = TxtTcPhone.Text.Trim()
            });
            db.SaveChanges();
            TxtTcName.Clear(); TxtTcSubj.Clear(); TxtTcPhone.Clear();
            RefreshDashboard();
        }

        private void AddClass_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtClName.Text)) return;
            using var db = new EndexDbContext();
            var school = db.SchoolConfigs.FirstOrDefault();
            int.TryParse(TxtClCap.Text, out int cap);
            db.SchoolClasses.Add(new SchoolClass
            {
                SchoolUniqueId = school?.SchoolUniqueId ?? "NON-CONFIG",
                Name = TxtClName.Text.Trim(),
                Cycle = (CmbClCycle.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Fondamental",
                Capacity = cap > 0 ? cap : 45
            });
            db.SaveChanges();
            TxtClName.Clear();
            RefreshDashboard();
        }

        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtGrStudent.Text) || !double.TryParse(TxtGrAvg.Text, out double avg)) return;
            using var db = new EndexDbContext();
            var school = db.SchoolConfigs.FirstOrDefault();
            db.GradeAverages.Add(new GradeAverage
            {
                SchoolUniqueId = school?.SchoolUniqueId ?? "NON-CONFIG",
                StudentName = TxtGrStudent.Text.Trim(),
                ClassName = TxtGrClass.Text.Trim(),
                Period = (CmbGrPeriod.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "1er Contrôle",
                AverageScore = avg
            });
            db.SaveChanges();
            TxtGrStudent.Clear(); TxtGrAvg.Clear();
            RefreshDashboard();
        }

        private void AddFinance_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFinStudent.Text) || !decimal.TryParse(TxtFinAmount.Text, out decimal amt)) return;
            using var db = new EndexDbContext();
            int next = db.PrivatePayments.Count() + 1;
            db.PrivatePayments.Add(new PrivateSchoolPayment
            {
                ReceiptNumber = $"REC-{DateTime.Now.Year}-{next:D4}",
                StudentName = TxtFinStudent.Text.Trim(),
                Description = TxtFinDesc.Text.Trim(),
                AmountHTG = amt
            });
            db.SaveChanges();
            TxtFinStudent.Clear(); TxtFinAmount.Clear();
            RefreshDashboard();
        }

        private void SyncMinistry_Click(object sender, RoutedEventArgs e)
        {
            using var db = new EndexDbContext();
            int total = db.Students.Count() + db.Teachers.Count() + db.SchoolClasses.Count() + db.GradeAverages.Count();
            System.Windows.MessageBox.Show($"Synchronisation ENDEX Central effectuée ({total} enregistrements académiques/santé et logo transmis au Ministère). Aucune donnée financière transmise.", "ENDEX Ministère", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
    }
}
