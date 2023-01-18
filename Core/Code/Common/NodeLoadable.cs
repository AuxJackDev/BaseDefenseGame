using Godot;

namespace RegionDefender.Core.Code.Common
{
    public abstract partial class NodeLoadable : Node
    {
        protected virtual void Load( )
        {
            
        }
        protected virtual void Unload( )
        {
            
        }

        public override void _Ready( )
        {
            base._Ready( );
            Load(  );
        }
        public override void _ExitTree( )
        {
            Unload(  );
            base._ExitTree( );
        }
        public override void _Notification( long what )
        {
            if ( what == NotificationWmCloseRequest )
            {
                Unload(  );
            }
            base._Notification( what );
        }
    }
}
