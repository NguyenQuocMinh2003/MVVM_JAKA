using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using jakaApi;
using jkType;
using UI_Jaka.Core;

namespace UI_Jaka.MVVM.ViewModel
{
    public class MoveViewModel : ObservableObject
    {
        public double J1 { get; set; }
        public double J2 { get; set; }
        public double J3 { get; set; }
        public double J4 { get; set; }
        public double J5 { get; set; }
        public double J6 { get; set; }

        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Rx { get; set; }
        public double Ry { get; set; }
        public double Rz { get; set; }

        private int _rshd;
        private Window _window;

        public RelayCommand MoveJCommand { get; }
        public RelayCommand MoveLCommand { get; }

        public MoveViewModel(int rshd, Window window,
            double j1, double j2, double j3, double j4, double j5, double j6,
            double x, double y, double z, double rx, double ry, double rz)
        {
            _rshd = rshd;
            _window = window;

            J1 = j1;
            J2 = j2;
            J3 = j3;
            J4 = j4;
            J5 = j5;
            J6 = j6;

            X = x;
            Y = y;
            Z = z;
            Rx = rx;
            Ry = ry;
            Rz = rz;

            MoveJCommand = new RelayCommand(o => MoveJ());
            MoveLCommand = new RelayCommand(o => MoveL());
        }
        private double DegToRad(double deg) => deg * Math.PI / 180.0;
        private double RadToDeg(double rad) => rad * 180.0 / Math.PI;

        private void MoveJ()
        {
            try 
            {
                var joints = new JKTYPE.JointValue();
                joints.jVal = new double[6]; // if struct uses array field
                joints.jVal[0] = DegToRad(J1);
                joints.jVal[1] = DegToRad(J2);
                joints.jVal[2] = DegToRad(J3);
                joints.jVal[3] = DegToRad(J4);
                joints.jVal[4] = DegToRad(J5);
                joints.jVal[5] = DegToRad(J6);
                double[] target = { J1, J2, J3, J4, J5, J6 };
                int ret = jakaAPI.joint_move(ref _rshd, ref joints, JKTYPE.MoveMode.ABS, true, 20); // vel, acc
                if (ret == 0)
                {
                    MessageBox.Show("MoveJ command sent OK");
                }
                else
                {
                    MessageBox.Show($"MoveJ failed, code: {ret}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in MoveJ: {ex.Message}");
                return;
            }
            //double[] target = { J1, J2, J3, J4, J5, J6 };
            finally
            {
                _window.Close();
            }
            
        }

        private void MoveL()
        {
            try
            {
                var pose = new JKTYPE.CartesianPose();

                // fill translation
                pose.tran.x = X;
                pose.tran.y = Y;
                pose.tran.z = Z;

                // SDK likely expects rpy in radians:
                pose.rpy.rx = DegToRad(Rx);
                pose.rpy.ry = DegToRad(Ry);
                pose.rpy.rz = DegToRad(Rz);

                int vel = 20;
                int acc = 20;

                // call SDK — example signature: linear_move(ref int handle, ref CartesianPose pose, MoveMode, bool block, int vel)
                int ret = jakaAPI.linear_move(ref _rshd, ref pose, JKTYPE.MoveMode.ABS, true, vel);
                if (ret == 0)
                {
                    MessageBox.Show("MoveL command sent OK.");
                }
                else
                {
                    MessageBox.Show($"MoveL failed, code: {ret}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"MoveL exception: {ex.Message}");
            }
            finally
            {
                _window.Close();
            }
        }

    }

}
