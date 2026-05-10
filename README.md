# Ender Jump
**Cooperative Mixed Reality Teleportation Experience**  
*Developed for the course: Interaction in Mixed Reality: Basic Concepts | Universität Konstanz (Feb 2024)*

![Alt text](Images/enderjump_1.png)

## Overview
*Ender Jump* is a cooperative VR/MR game inspired by Minecraft's Ender Pearl mechanic. Two players must navigate a series of evasive floating islands to reach the top-most ship and escape the void. Success relies on precise teamwork, communication, and synchronized physical interaction.

## Objective
- Traverse a series of floating islands that are too far apart for standard walking or jumping.
- Coordinate teleportation using "Ender Pearls".
- Reach the top-most island to complete the escape sequence.

## Controls & Interaction
The experience requires two players with different input methods. Both roles are essential for success.

| Player | Hardware | Key Actions |
|--------|----------|-------------|
| **Player 1** | Hand Tracking | • Automatically holds a pouch in the left hand<br>• `Pinch` gesture to pull out a half-pearl<br>• Place half-pearl into the wand to complete it<br>• `Sphere Casting` to hold evasive islands in place ("The Force")<br>• Limited hold duration requires active communication |
| **Player 2** | VR Controllers | • Right hand: Holds & throws the magic wand with the completed pearl<br>• Left hand: Non-interactive (represented as a small sphere)<br>• Aims and throws the pearl at the target island |

**Core Gameplay Loop:**
1. Player 1 stabilizes the target island using "The Force".
2. Player 2 throws the Ender Pearl.
3. **On hit:** Both players teleport to the pearl's location.
4. Players walk to the island's edge to prepare for the next jump.
5. If players teleport near the edge and one falls off, both are returned to the start.

## Technical Features
- **Full State Synchronization:** Player heads (with custom Minecraft skins), hands, magic wand, Ender Pearls, islands, and VFX/Audio are networked.
- **Physics-Based Interaction:** Realistic throwing mechanics and object collision.
- **Dynamic Evasion System:** Islands actively flee from incoming pearls, forcing the second player to intervene.
- **Avatar Customization:** Loadable Minecraft-style head skins.
- **Immersive Feedback:** Particle effects for pearl completion/teleportation, spatial audio cues, and fade-to-black transitions to prevent VR disorientation.

## Challenges & Limitations
During development, the team encountered several technical hurdles:
- **Networking Instability:** The Colibri framework struggled with peer-to-peer state management. Internet performance was a major bottleneck.
- **Performance Limits:** The network could not reliably handle >20 moving objects simultaneously.
- **Custom Solutions:** Implemented a custom lifetime and garbage collection system to prevent dead objects during disconnects.
- **Scope Constraints:** Advanced effects (dynamic particle trails, hold-time color indicators, fully floating island physics) were deprioritized due to time and performance limits.

## Contributors
- **Mārtiņš Dāvis Jembergs**
- **Mirza Özokyay**  
*Universität Konstanz | February 2024*
