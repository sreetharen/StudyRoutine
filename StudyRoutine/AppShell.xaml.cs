namespace StudyRoutine;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // The Dashboard, Tasks, Planner, and Timer pages are now automatically 
        // registered by the TabBar in the XAML file. 

        // We only need to manually register standalone/hidden routes here.
        Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
    }
}