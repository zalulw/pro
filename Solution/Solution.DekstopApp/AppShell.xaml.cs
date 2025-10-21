namespace Solution.DekstopApp
{
    public partial class AppShell : Shell
    {
        public AppShellViewModel ViewModel => this.BindingContext as AppShellViewModel;

        public AppShell(AppShellViewModel viewModel)
        {
            this.BindingContext = viewModel;
            InitializeComponent();
            ConfigureShellNavigation();
        }
        public AppShell()
        {
            InitializeComponent();
        }

        private static void ConfigureShellNavigation()
        {
            Routing.RegisterRoute(TalismanListView.Name, typeof(TalismanListView));
            Routing.RegisterRoute(CreateOrEditTalismanView.Name, typeof(CreateOrEditTalismanView));
            Routing.RegisterRoute(MainView.Name, typeof(MainView));
        }
    }
}

