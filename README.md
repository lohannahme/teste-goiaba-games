# teste-goiaba-games

Project Information

 - Unity Version: 6000.3.8f1

 - Render Pipeline: URP

 - Development Time: 18 hours and 9 minutes

Controls

    Keyboard and Mouse
     - WASD for movement
     - E to interact
     - Mouse scroll to change selected item on inventory
    
    Gamepad
     - Left stick for movement
     - South button
     - Right d-pad and Left d-pad to change selected item on inventory

Architecture Overview

 - The project was organized into independent systems, with the goal of keeping responsibilities separated and making the code easier to maintain and extend.


Main Systems

    - PlayerInputHandling: Handles player input detection.

    - PlayerMovement: Handles the player movement.

    - PlayerInventory: Handles the player inventory.

    - PlayerInteraction: Handles the player interaction with interactables.

    - DilogueManager: Handles NPC conversations and dialogue progression.

    - QuestManager: Manages objectives involving item collection and delivery to NPCs.

Technical Decisions

    - Separation of Responsibilities: Systems were divided according to their specific responsibilities to reduce coupling and simplify maintenance.

    - Abstract class for Interactions: Implemented a base abstract class to centralize common interaction behavior, allowing different interactable objects, such as NPCs and collectible items, to share the same structure while implementing their own specific logic.

    - Event-Based Communication: Events are used when systems need to communicate without maintaining unnecessary direct references, such as inventory updates.

    - Singleton Pattern: Used for systems that require global access, such as scene transitions, avoiding multiple instances of the same manager.

    - DOTween: Used to simplify UI animations and scene transition effects.

What Could Be Improved With More Time

    With additional development time, I would focus on:
        - Minigames systems
        - Fix some bugs
        - Adding more feedback (Audio, VFXs)
        - Improve the scenario
        - Add game save

## Third-Party Assets

UI Pack – Adventure
 - Creator: Kenney

 - License: CC0 1.0 Universal (Public Domain)

 - Source: https://kenney.nl/assets/ui-pack-adventure


Little Monsters - Character Pack 01
 - Creator: Ruby's Studio

 - License: Extension Asset

 - Source: https://assetstore.unity.com/packages/2d/characters/little-monsters-character-pack-01-430490