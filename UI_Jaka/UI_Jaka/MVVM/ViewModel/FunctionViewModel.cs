using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows; // Để hiển thị MessageBox
using System.Windows.Input;
using System.Windows.Threading;
using jakaApi;       // SDK của JAKA
using jkType;
using UI_Jaka.Core;        // Namespace chứa kiểu dữ liệu (JointValue, Pose,...)
using UI_Jaka.MVVM.Model;
using UI_Jaka.MVVM.View;
using static UI_Jaka.MVVM.Model.RobotState;

namespace UI_Jaka.MVVM.ViewModel
{
    class FunctionViewModel : ObservableObject
    {
        // ================================
        //  PUBLIC BINDING PROPERTIES
        // ================================
        private string _ipAddress = "192.168.1.28";
        public string IpAddress
        {
            get => _ipAddress;
            set { _ipAddress = value; OnPropertyChanged(); }
        }

        private string _logText = "";
        public string LogText
        {
            get => _logText;
            set { _logText = value; OnPropertyChanged(); }
        }

        private bool _connected = false;
        public bool Connected
        {
            get => _connected;
            set
            {
                _connected = value;
                OnPropertyChanged();

                RefreshCommands();
            }
        }

        //private bool _enabled = false;
        //public bool Enabled
        //{
        //    get => _enabled;
        //    set
        //    {
        //        _enabled = value;
        //        OnPropertyChanged();
        //        RefreshCommands();
        //    }
        //}
        private bool _isStopped = false;
        public bool IsStopped
        {
            get => _isStopped;
            set
            {
                _isStopped = value;
                OnPropertyChanged();
                RefreshCommands();
            }
        }

        private bool _powerOn = false;
        public bool PowerOn
        {
            get => _powerOn;
            set
            {
                _powerOn = value;
                OnPropertyChanged();
                RefreshCommands();
            }
        }

        private bool _enabled = false;
        public bool Enabled
        {
            get => _enabled;
            set
            {
                _enabled = value;
                OnPropertyChanged();
                RefreshCommands();
            }
        }




        // property robotState and timer to update 
        private readonly DispatcherTimer _pollTimer;

        private RobotState _robotState = new RobotState();
        public RobotState RobotState
        {
            get => _robotState;
            set
            {
                _robotState = value;
                OnPropertyChanged();
            }
        }
        // =============================
        // PAYLOAD INPUT BINDING
        // =============================
        private double _payloadMass;
        public double PayloadMass
        {
            get => _payloadMass;
            set { _payloadMass = value; OnPropertyChanged(); }
        }

        private double _centroidX;
        public double CentroidX
        {
            get => _centroidX;
            set { _centroidX = value; OnPropertyChanged(); }
        }

        private double _centroidY;
        public double CentroidY
        {
            get => _centroidY;
            set { _centroidY = value; OnPropertyChanged(); }
        }

        private double _centroidZ;
        public double CentroidZ
        {
            get => _centroidZ;
            set { _centroidZ = value; OnPropertyChanged(); }
        }
        private bool _isEditingPayload = false;
        public bool IsEditingPayload
        {
            get => _isEditingPayload;
            set
            {
                _isEditingPayload = value;
                OnPropertyChanged();
            }
        }

        public double RobotPayloadMass { get; set; }
        public double RobotPayloadX { get; set; }
        public double RobotPayloadY { get; set; }
        public double RobotPayloadZ { get; set; }




        private void RefreshCommands()
        {
            //(PowerOnCommand as RelayCommand)?.RaiseCanExecuteChanged();
            //(EnableCommand as RelayCommand)?.RaiseCanExecuteChanged();
            //(DisableCommand as RelayCommand)?.RaiseCanExecuteChanged();
            //(PowerOffCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DisconnectCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (EmergencyStopCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (PowerToggleCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (EnableToggleCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SetPayloadCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
        // ================================
        //  COMMANDS
        // ================================
        public ICommand ConnectCommand { get; }
        //public ICommand PowerOnCommand { get; }
        //public ICommand EnableCommand { get; }
        //public ICommand DisableCommand { get; }
        //public ICommand PowerOffCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand EmergencyStopCommand { get; }
        public ICommand PowerToggleCommand { get; }
        public ICommand EnableToggleCommand { get; }
        public ICommand SetPayloadCommand { get; }
        public ICommand BeginEditPayloadCommand { get; }
        public ICommand EndEditPayloadCommand { get; }


        // ================================
        // INTERNAL FIELDS
        // ================================
        private int rshd;

        // ================================
        //  CONSTRUCTOR
        // ================================
        public FunctionViewModel()
        {
            ConnectCommand = new RelayCommand(o => Connect());
            //PowerOnCommand = new RelayCommand(o => PowerOn(), o => Connected);
            //EnableCommand = new RelayCommand(o => Enable(), o => Connected && !Enabled);
            //DisableCommand = new RelayCommand(o => Disable(), o => Connected && Enabled);
            //PowerOffCommand = new RelayCommand(o => PowerOff(), o => Connected && !Enabled);
            DisconnectCommand = new RelayCommand(o => Disconnect(), o => Connected);
            EmergencyStopCommand = new RelayCommand(o => EmergencyStop());
            PowerToggleCommand = new RelayCommand(o => TogglePower(), o => Connected);

            EnableToggleCommand = new RelayCommand(o => ToggleEnable(), o => Connected && PowerOn);
            SetPayloadCommand = new RelayCommand(o => SetPayload(), o => Connected && Enabled);
            BeginEditPayloadCommand = new RelayCommand(o => IsEditingPayload = true);
            EndEditPayloadCommand = new RelayCommand(o => IsEditingPayload = false);



            // Initialize polling timer
            _pollTimer = new DispatcherTimer();
            _pollTimer.Interval = TimeSpan.FromMilliseconds(200);
            _pollTimer.Tick += PollRobotState;

        }

        // ================================
        //  LOGIC
        // ================================
        private void Connect()
        {
            Log($"Đang kết nối đến robot tại {IpAddress} ...");

            int ret = jakaAPI.create_handler(IpAddress, ref rshd);
            Connected = ret == 0;

            if (Connected)
            {
                Log("✅ Kết nối thành công! / bắt đầu đọc trạng thái robot");


                _pollTimer.Start();
            }
            else Log($"❌ Kết nối thất bại! Code: {ret}");

        }
        private void Disconnect()
        {
            Log("Đang ngắt kết nối...");
            int ret = jakaAPI.destory_handler(ref rshd);
            Connected = ret != 0;
            if (!Connected)
            {
                Log("🔌 Ngắt kết nối thành công! / Dừng đọc trạng thái robot");
                _pollTimer.Stop();
            }
            else
                Log($"❌ Ngắt kết nối thất bại! Code: {ret}");
        }

        private void EmergencyStop()
        {
            Log("⛔ EMERGENCY STOP được kích hoạt! Dừng robot ngay lập tức...");

            int ret = jakaAPI.motion_abort(ref rshd);

            if (ret == 0)
            {
                IsStopped = true;
                Log("🛑 Robot đã dừng khẩn cấp!");
            }
            else
            {
                Log($"❌ Emergency Stop thất bại! Code: {ret}");
            }
        }
        private void TogglePower()
        {
            if (!PowerOn)
            {
                Log("Đang Power ON...");

                int ret = jakaAPI.power_on(ref rshd);

                if (ret == 0)
                {
                    PowerOn = true;
                    RobotState.PowerOn = true;
                    RobotState.LastUpdate = DateTime.Now;
                    Log("⚡ Power ON thành công!");
                }
                else Log($"❌ Power ON thất bại! Code: {ret}");
            }
            else
            {
                Log("Đang Power OFF...");

                int ret = jakaAPI.power_off(ref rshd);

                if (ret == 0)
                {
                    PowerOn = false;
                    Enabled = false; // auto disable
                    RobotState.PowerOn = false;
                    RobotState.Enabled = false;
                    RobotState.LastUpdate = DateTime.Now;
                    Log("❎ Power OFF thành công!");
                }
                else Log($"❌ Power OFF thất bại! Code: {ret}");
            }
        }
        private void ToggleEnable()
        {
            if (!Enabled)
            {
                Log("Đang Enable Robot...");

                int ret = jakaAPI.enable_robot(ref rshd);

                if (ret == 0)
                {
                    Enabled = true;
                    RobotState.Enabled = true;
                    RobotState.LastUpdate = DateTime.Now;
                    Log("💡 Enable thành công!");
                }
                else Log($"❌ Enable thất bại! Code: {ret}");
            }
            else
            {
                Log("Đang Disable Robot...");

                int ret = jakaAPI.disable_robot(ref rshd);

                if (ret == 0)
                {
                    Enabled = false;
                    RobotState.Enabled = false;
                    RobotState.LastUpdate = DateTime.Now;

                    Log("🔌 Disable thành công!");
                }
                else Log($"❌ Disable thất bại! Code: {ret}");
            }
        }


        // ================================
        //  LOG HELPER
        // ================================
        private void Log(string msg)
        {
            LogText += $"{DateTime.Now:HH:mm:ss} - {msg}\n";
        }


        //read status robotState

        private double ToDegree(double rad)
        {
            return rad * 180.0 / Math.PI;
        }

        private void PollRobotState(object? sender, EventArgs e)
        {
            if (!Connected) return;

            //var newState = new RobotState();
            // 1. Đọc trạng thái power & enable
            JKTYPE.RobotState state = new JKTYPE.RobotState();
            int ret1 = jakaAPI.get_robot_state(ref rshd, ref state);

            if (ret1 == 0)
            {
                // update model copy
                RobotState.PowerOn = state.poweredOn == 1;
                RobotState.Enabled = state.servoEnabled == 1;
                RobotState.Error = state.estoped == 1;
                RobotState.LastUpdate = DateTime.Now;

                // keep ViewModel-level flags in sync so bindings and command CanExecute update
                PowerOn = RobotState.PowerOn;
                //Enabled = RobotState.Enabled;
                IsStopped = RobotState.Error;

                // Trigger error flash if estoped

            }

            // 2. Đọc joint hiện tại
            JKTYPE.JointValue j = new JKTYPE.JointValue();
            int ret2 = jakaAPI.get_joint_position(ref rshd, ref j);

            if (ret2 == 0)
            {
                RobotState.Joints = new double[]
                {
                    ToDegree(j.jVal[0]),
                    ToDegree(j.jVal[1]),
                    ToDegree(j.jVal[2]),
                    ToDegree(j.jVal[3]),
                    ToDegree(j.jVal[4]),
                    ToDegree(j.jVal[5])
                };
            }

            // 3. Đọc Cartesian Pose
            JKTYPE.CartesianPose pose = new JKTYPE.CartesianPose();
            int ret3 = jakaAPI.get_tcp_position(ref rshd, ref pose);

            if (ret3 == 0)
            {
                RobotState.TcpPose = new double[]
                {
                    pose.tran.x,
                    pose.tran.y,
                    pose.tran.z,
                    ToDegree(pose.rpy.rx),
                    ToDegree(pose.rpy.ry),
                    ToDegree(pose.rpy.rz)
                };
            }



            // 5. Payload
            JKTYPE.PayLoad payload = new JKTYPE.PayLoad();
            int ret5 = jakaAPI.get_payload(ref rshd, ref payload);

            if (ret5 == 0)
            {
                RobotState.Payload.Mass = payload.mass;
                RobotState.Payload.Cx = payload.centroid.x;
                RobotState.Payload.Cy = payload.centroid.y;
                RobotState.Payload.Cz = payload.centroid.z;

                if(!IsEditingPayload)
                {
                    RobotPayloadMass = payload.mass;
                    RobotPayloadX = payload.centroid.x;
                    RobotPayloadY = payload.centroid.y;
                    RobotPayloadZ = payload.centroid.z;

                    OnPropertyChanged(nameof(RobotPayloadMass));
                    OnPropertyChanged(nameof(RobotPayloadX));
                    OnPropertyChanged(nameof(RobotPayloadY));
                    OnPropertyChanged(nameof(RobotPayloadZ));
                }    
                // Đồng bộ ngược về textbox
                

            }


            // 6. Mode

            //RobotState=newState;
            OnPropertyChanged(nameof(RobotState));
        }
        private void SetPayload()
        {
            var win = new SetPayloadWindow();

            win.DataContext = new SetPayloadViewModel(
                rshd,
                win,
                RobotPayloadMass,
                RobotPayloadX,
                RobotPayloadY,
                RobotPayloadZ
            );

            bool? result = win.ShowDialog();

            if (result == true)
            {
                Log("Payload updated successfully!");
            }
        }

    }


}

