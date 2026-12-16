# Multiplayer-Network
Host Controls:
  Starting the game
  Controlling the round information (timers/gold requirements)
  Processing movement and attacks
  managing HP and stamina
  handling block and gold behavior
  eliminating players who failed
  determining winner
Clients Control:
  Reading and sending inputs to the server
  Controlling their local camera
  Displaying HP, Stamina, Gold Count
  Displaying synced player and round info
  Seeing other players
Relay:
  The host creates a multiplayer session through the Unity Multiplayer Services
    Join code is made to share for others to join
  Max Session Size = 15
Problem/Limitation:
  disconnecting. 
    When the host closes the game, the session ends with them because they are also the server
    When a player closes out of the game, their character stays in the game
