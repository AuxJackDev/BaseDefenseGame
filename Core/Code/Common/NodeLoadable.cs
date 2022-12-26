using Godot;

namespace RegionDefender.Core.Code.Common
{
    public abstract partial class NodeLoadable : Node
    {
        protected virtual void OnEnable( )
        {
            
        }
        protected virtual void OnDisable( )
        {
            
        }

        public override void _Ready( )
        {
            base._Ready( );
            OnEnable(  );
        }
        public override void _ExitTree( )
        {
            OnDisable(  );
            base._ExitTree( );
        }
        public override void _Notification( long what )
        {
            if ( what == NotificationWmCloseRequest )
            {
                OnDisable(  );
            }
            base._Notification( what );
        }
    }
}
