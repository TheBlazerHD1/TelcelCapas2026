using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Telcel.Business.Services;
using Telcel.UI.Commands;

namespace Telcel.UI.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {// Propiedades
        private string _usuario = "Usuario";
        private readonly AutenticacionService _auth;
        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value;
                OnPropertyChanged(nameof(Usuario));
            }
        }

        private string _password = "Password";
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        private string _passwordSecure = "Password";
        public string PasswordSecure
        {
            get => _passwordSecure;
            set
            {
                _passwordSecure = value;
                OnPropertyChanged(nameof(PasswordSecure));
            }
        }

        private bool _mostrarPassword = false;
        public bool MostrarPassword
        {
            get => _mostrarPassword;
            set
            {
                _mostrarPassword = value;
                OnPropertyChanged(nameof(MostrarPassword));
                OnPropertyChanged(nameof(PasswordVisible));
                OnPropertyChanged(nameof(PasswordBoxVisible));
            }
        }

        public Visibility PasswordVisible => MostrarPassword ? Visibility.Visible : Visibility.Collapsed;
        public Visibility PasswordBoxVisible => MostrarPassword ? Visibility.Collapsed : Visibility.Visible;

        public string TipoUsuario { get; private set; }

        // Comandos
        public ICommand CerrarCommand { get; }
        public ICommand MinimizarCommand { get; }
        public ICommand MaximizarCommand { get; }
        public ICommand UsuarioGotFocusCommand { get; }
        public ICommand UsuarioLostFocusCommand { get; }
        public ICommand PasswordGotFocusCommand { get; }
        public ICommand PasswordLostFocusCommand { get; }
        public ICommand MostrarPasswordCommand { get; }
        public ICommand IniciarSesionCommand { get; }

        public LoginViewModel()
        {
            CerrarCommand = new RelayCommand(Cerrar);
            MinimizarCommand = new RelayCommand<Window>(Minimizar);
            MaximizarCommand = new RelayCommand<Window>(Maximizar);

            UsuarioGotFocusCommand = new RelayCommand(UsuarioGotFocus);
            UsuarioLostFocusCommand = new RelayCommand(UsuarioLostFocus);
            PasswordGotFocusCommand = new RelayCommand(PasswordGotFocus);
            PasswordLostFocusCommand = new RelayCommand(PasswordLostFocus);

            MostrarPasswordCommand = new RelayCommand(ToggleMostrarPassword);
            IniciarSesionCommand = new RelayCommand<Window>(IniciarSesion);
        }

        private void Maximizar(Window ventana)
        {
            if (ventana != null)
            {
                ventana.WindowState = ventana.WindowState == WindowState.Normal
                    ? WindowState.Maximized
                    : WindowState.Normal;
            }
        }

        private void Minimizar(Window ventana)
        {
            if (ventana != null)
            {
                ventana.WindowState = WindowState.Minimized;
            }
        }

        private void Cerrar()
        {
            Application.Current.Shutdown();
        }

        private void UsuarioGotFocus()
        {
            if (Usuario == "Usuario")
                Usuario = string.Empty;
        }

        private void UsuarioLostFocus()
        {
            if (string.IsNullOrEmpty(Usuario))
                Usuario = "Usuario";
        }

        private void PasswordGotFocus()
        {
            if (MostrarPassword)
            {
                if (Password == "Password")
                    Password = string.Empty;
            }
            else
            {
                if (PasswordSecure == "Password")
                    PasswordSecure = string.Empty;
            }
        }

        private void PasswordLostFocus()
        {
            if (MostrarPassword)
            {
                if (string.IsNullOrEmpty(Password))
                    Password = "Password";
            }
            else
            {
                if (string.IsNullOrEmpty(PasswordSecure))
                    PasswordSecure = "Password";
            }
        }

        private void ToggleMostrarPassword()
        {
            if (MostrarPassword)
            {
                PasswordSecure = Password;
            }
            else
            {
                Password = PasswordSecure;
            }

            MostrarPassword = !MostrarPassword;
        }

        private void IniciarSesion(Window ventana)
        {
            string usuario = Usuario;
            string pass = MostrarPassword ? Password : PasswordSecure;

            if (string.IsNullOrEmpty(usuario) || usuario == "Usuario" ||
                string.IsNullOrEmpty(pass) || pass == "Password")
            {
                MessageBox.Show("Por favor, ingresa tu usuario y contraseña.");
                return;
            }

            string tipoUsuario = ;

            if (tipoUsuario != null)
            {
                TipoUsuario = tipoUsuario;
                if (ventana != null)
                {
                    ventana.DialogResult = true;
                }
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
