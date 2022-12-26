using FirstContact.Core.Code.Autoloads;
using FirstContact.Core.Code.Data;

using Godot;

namespace FirstContact.Core.Code.UIControllers;

public partial class PauseMenuMainController : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager = GetNode<GameManager>( "/root/GameManager" );
		_mouseSenseLabelNode = GetNode( "BackgroundPanel" ).GetNode<Label>( "MouseSensLabel" );
		_mouseSenseSliderNode = _mouseSenseLabelNode.GetNode<HSlider>( "HSlider" );

		int percentVal = Mathf.RoundToInt( GameManager.UserConfig.MouseSensitivity * 100f );
		//_mouseSenseLabelNode.Text = $"Current: {percentVal}";
		_mouseSenseSliderNode.Value = percentVal;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void OnMouseSenseSliderChanged( float newValue )
	{
		if ( lastValue != newValue )
		{
			lastValue = newValue;

			float cleanVal = Mathf.Clamp( newValue * 0.01f, 0.1f, 1f );
			
			UserConfigData config = GameManager.UserConfig;
			config.MouseSensitivity = cleanVal;
			GameManager.SaveConfigData( config );

			_mouseSenseLabelNode.Text = $"Current: { Mathf.RoundToInt( cleanVal * 100f ) }";
		}
	}

	private float lastValue = 50;

	protected GameManager GameManager { get; private set; }
	private HSlider _mouseSenseSliderNode;
	private Label _mouseSenseLabelNode;
}