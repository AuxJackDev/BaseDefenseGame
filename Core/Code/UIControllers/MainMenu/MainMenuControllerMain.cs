using System;

using Godot;

using RegionDefender.Core.Code.Autoloads;
using RegionDefender.Core.Code.Data;

namespace RegionDefender.Core.Code.UIControllers.MainMenu;

public partial class MainMenuControllerMain : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager = GetNode<GameManager>( "/root/GameManager" );
		_usernameLineEditNode = GetNode<LineEdit>( "UsernameLineEdit" );
		
		_usernameLineEditNode.Text = GameManager.UserConfig.Username;
	}

	private void OnMainPlayButtonPressed( )
	{
		GameManager.GotoScene( GameManager.ClientEnvScenePath, true );
	}

	private void OnMainUsernameTextChanged( string newText )
	{
		GameManager.UserConfig.Username = newText;
		GameManager.SaveConfigData( GameManager.UserConfig );
	}
	
	protected GameManager GameManager { get; private set; }
	
	private LineEdit _usernameLineEditNode;
}