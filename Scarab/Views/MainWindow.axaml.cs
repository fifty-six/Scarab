using System.Reactive.Disposables.Fluent;

namespace Scarab.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();

        this.WhenActivatedVM((vm, d) =>
        {
            vm.WhenAnyValueUnsafe(x => x.Content).Subscribe(v =>
              {
                  if (v is not null)
                      ModListTab.Content = v;
              })
              .DisposeWith(d);
        });
    }
}