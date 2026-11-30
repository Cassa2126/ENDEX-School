using System.Windows;
using ENDEX.School.Data;

namespace ENDEX.School
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using var db = new EndexDbContext();
            db.EnsureCleanDatabase();
            // Base de données 100% vierge (0 élève, 0 classe, 0 enseignant) au démarrage
        }
    }
}
