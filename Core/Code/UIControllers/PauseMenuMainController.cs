using RegionDefender.Core.Code.Autoloads;
using RegionDefender.Core.Code.Data;
using RegionDefender.Core.Code.Networking.Core;
using RegionDefender.Core.Code.States;

using Godot;

using ClientState = RegionDefender.Core.Code.States.ClientState;
using GameManager = RegionDefender.Core.Code.Autoloads.GameManager;

namespace RegionDefender.Core.Code.UIControllers;

public partial class PauseMenuMainController : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager = GetNode<GameManager>( "/root/GameManager" );
		_mouseSenseLabelNode = GetNode( "BackgroundPanel" ).GetNode<Label>( "MouseSensLabel" );
		_mouseSenseSliderNode = _mouseSenseLabelNode.GetNode<HSlider>( "HSlider" );

		_mouseSenseSliderNode.Value = GameManager.UserConfig.MouseSensitivity;

	}
	
	public void OnMouseSenseSliderChanged( float newValue )
	{
		if ( !Mathf.IsEqualApprox( lastValue, newValue ) ) 
			return;
		
		
		lastValue = newValue;

		float cleanVal = Mathf.Clamp( newValue * 0.01f, 0.1f, 1f );
			
		UserConfigData config = GameManager.UserConfig;
		config.MouseSensitivity = cleanVal;
		GameManager.SaveConfigData( config );

		_mouseSenseLabelNode.Text = $"Current: { Mathf.RoundToInt( cleanVal * 100f ) }";
	}
	private void OnQuitButtonPressed( )
	{
		if ( GameManager.GameState is ClientState clientState )
		{
			clientState.SendPacketReliable( new DisconnectPacket(  )
			{
				Reason = "Quitting",
			});
		}
		GetTree(  ).Quit( );
	}

	private float lastValue = 50;

	protected GameManager GameManager { get; private set; }
	private HSlider _mouseSenseSliderNode;
	private Label _mouseSenseLabelNode;
}