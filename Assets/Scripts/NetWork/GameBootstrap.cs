using Unity.NetCode;
using UnityEngine;

public class GameBootstrap : ClientServerBootstrap
{
    public override bool Initialize(string defaultWorldName)
    {
        Application.runInBackground = true;
        AutoConnectPort = 7979;
        return base.Initialize(defaultWorldName);

        //CreateDefaultClientServerWorlds();
        //CreateLocalWorld(defaultWorldName);
        //return true;
    }
}