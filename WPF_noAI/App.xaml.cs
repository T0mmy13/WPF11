using System.Configuration;
using System.Data;
using System.Windows;
using WPF_noAI.Classes;

namespace WPF_noAI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeHelper.ApplySaved();
        }
    }

}