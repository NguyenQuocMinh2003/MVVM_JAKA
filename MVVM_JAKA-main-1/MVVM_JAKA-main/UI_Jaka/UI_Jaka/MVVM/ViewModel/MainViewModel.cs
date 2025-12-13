
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using UI_Jaka.Core;

namespace UI_Jaka.MVVM.ViewModel
{
    class MainViewModel : ObservableObject
    {

        public RelayCommand HomeViewCommand { get; set; }
        public RelayCommand FunctionViewCommand { get; set; }
        public RelayCommand SettingViewCommand { get; set; }   

        public HomeViewModel HomeVM { get; set; }

        public FunctionViewModel FunctionVM { get; set; }
        public SettingViewModel SettingVM { get; set; }

        private object _currentView;

        public object CurrenView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            HomeVM = new HomeViewModel();
            FunctionVM = new FunctionViewModel();
            SettingVM = new SettingViewModel(RobotSession.Rshd);

            CurrenView = HomeVM;

            HomeViewCommand = new RelayCommand(o =>
            {
                CurrenView = HomeVM;
            });

            FunctionViewCommand = new RelayCommand(o =>
            {
                CurrenView = FunctionVM;
            });

            SettingViewCommand = new RelayCommand(o =>
            {
                CurrenView = SettingVM;
            });
        }
    }
}
