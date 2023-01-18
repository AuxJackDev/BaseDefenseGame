using System;

using Godot;

namespace RegionDefender.Core.Code.Data
{
    public class UserConfigData
    {
        public float MouseSensitivity { get; set; } = 100f;

        public string Username
        {
            get
            {
                return UsernameValue;
            }
            set
            {
                SetUsername( value );
            }
        }

        private string UsernameValue { get; set; } = "";

        private void SetUsername( string newName )
        {
            string usrName = newName;
            if ( usrName == string.Empty )
            {
                uint rndNum = GD.Randi( ) % 512;
                usrName = $"User_{rndNum}";
            }
            if ( usrName.Length > 16 )
            {
                usrName = usrName.Substring( 0, 15 );
            }
            UsernameValue = newName;
        }
    }
}
