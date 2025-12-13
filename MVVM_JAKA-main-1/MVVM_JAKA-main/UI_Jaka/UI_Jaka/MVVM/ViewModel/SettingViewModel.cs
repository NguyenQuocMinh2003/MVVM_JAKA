
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using jakaApi;
using jkType;
using UI_Jaka.Core;
using UI_Jaka.MVVM.View;

namespace UI_Jaka.MVVM.ViewModel
{
    public class SettingViewModel : ObservableObject
    {
        //private int _rshd;
        private DispatcherTimer _timer;

        // ====== JOINT PROPERTIES =====
        public double J1 { get; set; }
        public double J2 { get; set; }
        public double J3 { get; set; }
        public double J4 { get; set; }
        public double J5 { get; set; }
        public double J6 { get; set; }

        public string J1Disp => $"J1: {J1:F2}";
        public string J2Disp => $"J2: {J2:F2}";
        public string J3Disp => $"J3: {J3:F2}";
        public string J4Disp => $"J4: {J4:F2}";
        public string J5Disp => $"J5: {J5:F2}";
        public string J6Disp => $"J6: {J6:F2}";

        // ====== CARTESIAN PROPERTIES =====
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Rx { get; set; }
        public double Ry { get; set; }
        public double Rz { get; set; }

        public string XDisp => $"X: {X:F2}";
        public string YDisp => $"Y: {Y:F2}";
        public string ZDisp => $"Z: {Z:F2}";
        public string RxDisp => $"Rx: {Rx:F2}";
        public string RyDisp => $"Ry: {Ry:F2}";
        public string RzDisp => $"Rz: {Rz:F2}";

        public RelayCommand OpenMovePopupCommand { get; }

        public SettingViewModel(int rshd)
        {
            RobotSession.Rshd = rshd;

            OpenMovePopupCommand = new RelayCommand(o => OpenMovePopup());

            StartUpdate();
        }

        private void StartUpdate()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(200);
            _timer.Tick += (s, e) => ReadRobotState();
            _timer.Start();
        }
        private double ToDegree(double rad)
        {
            return rad * 180.0 / Math.PI;
        }
        private void ReadRobotState()
        {
            // SDK đọc joint
            JKTYPE.JointValue j = new JKTYPE.JointValue();
            jakaAPI.get_joint_position(ref RobotSession.Rshd, ref j);
            J1 = ToDegree(j.jVal[0]);
            J2 = ToDegree(j.jVal[1]);
            J3 = ToDegree(j.jVal[2]);
            J4 = ToDegree(j.jVal[3]);
            J5 = ToDegree(j.jVal[4]);
            J6 = ToDegree(j.jVal[5]);

            OnPropertyChanged(nameof(J1Disp));
            OnPropertyChanged(nameof(J2Disp));
            OnPropertyChanged(nameof(J3Disp));
            OnPropertyChanged(nameof(J4Disp));
            OnPropertyChanged(nameof(J5Disp));
            OnPropertyChanged(nameof(J6Disp));

            // SDK đọc cartesian
            JKTYPE.CartesianPose pose = new JKTYPE.CartesianPose();
            jakaAPI.get_tcp_position(ref RobotSession.Rshd, ref pose);

            X = pose.tran.x;
            Y = pose.tran.y;
            Z = pose.tran.z;
            Rx = ToDegree(pose.rpy.rx);
            Ry = ToDegree(pose.rpy.ry);
            Rz = ToDegree(pose.rpy.rz);

            OnPropertyChanged(nameof(XDisp));
            OnPropertyChanged(nameof(YDisp));
            OnPropertyChanged(nameof(ZDisp));
            OnPropertyChanged(nameof(RxDisp));
            OnPropertyChanged(nameof(RyDisp));
            OnPropertyChanged(nameof(RzDisp));
        }

        private void OpenMovePopup()
        {
            var win = new MoveWindow();

            win.DataContext = new MoveViewModel(
                RobotSession.Rshd,
                win,
                J1, J2, J3, J4, J5, J6,
                X, Y, Z, Rx, Ry, Rz
            );

            win.ShowDialog();
        }
    }
}