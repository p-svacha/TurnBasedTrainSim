using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crew : MonoBehaviour
{
    public Game Game;
    public Train Train => Game.Train;
    public List<Character> Characters = new List<Character>();

    public void Init(Game game)
    {
        Game = game;
    }

    public void CreateStarterCrew()
    {
        AddCharacterToCrew("Ava");
        AddCharacterToCrew("Juno");
        AddCharacterToCrew("Luna");
    }

    public void AddCharacterToCrew(string name)
    {
        GameObject characterObject = Instantiate(ResourceManager.LoadPrefab("Prefabs/Characters/Human"), transform);
        characterObject.layer = WorldManager.Layer_Crew;
        Character character = characterObject.AddComponent<Character>();
        character.Init(name);
        character.TeleportOnTile(Train.GetRandomEmptyTile(), HelperFunctions.GetRandomDirection4());
        Characters.Add(character);
    }
}
