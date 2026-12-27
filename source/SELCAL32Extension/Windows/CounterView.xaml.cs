using System.Windows.Controls;
using SELCAL32Extension.ViewModels;

namespace SELCAL32Extension.Windows;

public partial class CounterView : UserControl
{
    public CounterView(CounterViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
