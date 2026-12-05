# VRP A1: Job Simulator Interaction Moments

Student: Hussein, 20251359
Unity version: 6.3.7
Video: Video/VRP_A1_Hussein.mp4
Video chapters: M1 00:00 · M2 04:29 · M3 6:37

Reference video: Job Simulator, Full Game Walkthrough, No Commentary (99TH VR)

## How to test

1. Open UnityProject/ in Unity 6.3.7
2. Open Assets/_Project/Scenes/M1_Hussein.unity (also M2_Hussein.unity, M3_Hussein.unity)
3. Press Play (XR Device Simulator is in the scene) / or build to Quest
4. Controls: wasd to move and g to interact with things in the scene
5. Reset: Reset button in the scene to reset the moment

## M1: Food making (Gourmet chef)

- Goal / end state: Cook the ordered food item and put it on the tray. The moment ends when the cooked item is on the tray.
- Moment timestamp in reference video: 33:32–34:09

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up the order ticket and read the order | 33:32 | Grab & throw | Grip | 0 | -- |
| 2 | Open the cabinet to get the food (slide the door open) | 33:34 | Hinged or sliding parts | Grip + slide the door | 1 | Door opend, food unlocked and visible |
| 3 | Pick up the food item | 33:48 | Grab & throw | Grip | 2 (cabinet open) | -- |
| 4 | Place the item on the grill and wait until grilled (don't over grill) | 33:51 | Socket / place + Combine / transform | Grip + release, then wait | 3 |  sound, colour changes raw → cooked |
| 5 | Place the cooked item on the tray | 34:09 | Socket / place | Grip + release | 4 (item cooked) |  sound, green light, completion sound |

- Flow diagram:

```mermaid
flowchart TD
    A[1 Grab order ticket] --> B[2 Open cabinet]
    B --> C[3 Pick up food]
    C --> G[4 Place on grill, wait to cook]
    G -->|removed while cooked| D[5 Place on tray]
    G -->|left too long| W1[Over grilled: item burns, buzz + red]
    W1 --> R[Reset moment]
    C -->|tray before grill| W2[Wrong order: error feedback]
    W2 --> R
    D --> E[Moment complete]
```

- Wrong actions handled:
  - Food grabbed before the cabinet is open: the food is not reachable (the food is locked until the door is slid open).
  - Over grilled: item turns black, buzz sound and red light. The player must reset or put back the item on the grill.
  - Wrong order (for example putting the food on the tray before it is cooked): dosent get accepted by the tray has to be cooked first .
- Implementation (sequence controller + scripts): `MomentController` (Common) holds the step list and unlocks each step in order. `StepReporter` on each interactable reports its step index through XRI events. `SlideDoor` (door slides along one axis between limits, latches open, fires `OnOpened` past a serialized distance). `Grill` runs the cook and burn timers. `SocketTagCheck` accepts only the right item on the grill and tray. `Feedback` plays a sound and a colour flash for each step.
  
-  Differences from Job Simulator / known issues:
 Simplified to one food item instead of multiple ingredients.
  Uses basic placeholder geometry instead of detailed models.

## M2: Shredder (Office worker)

- Goal / end state: Shred an item. The moment ends when the item has been shredded and disappears.
- Moment timestamp in reference video: 25:26–25:35

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up an item from the set to shred | 25:26 | Grab & throw | Grip | 0 | ---  |
| 2 | Put the item into the shredder | 25:32 | Socket / place | Grip + release | 1 |  sound, item dissapear, light on yellow |
| 3 | Pull the lever handle and let go to start the shredder | 25:30 | Lever, knob, dial | Grip + pull, then release | 2 (item inside) | handle goes back to its orignal place after pulling it  |
| 4 | The item is shredded and disappears | 25:35 | Combine / transform | None (machine response) | 3 | Shred sound, completion light on green |

Note on order: in the reference video the lever is pulled (25:30) before the item is put in (25:32). In my build the lever is locked until an item is in the shredder so you cant complete the last step before putting an item in the shredder, so the order is item first, then lever. This keeps the dependency (lever requires item).

- Flow diagram:

```mermaid
flowchart TD
    A[1 Pick up item] --> B[2 Put item in shredder]
    B --> C[3 Pull lever]
    C --> D[4 Item shredded]
    D --> E[Moment complete]
    A -->|lever pulled with nothing inside| W1[Nothing happens]
    B -->|wrong object| W2[Item rejected and ejected]
    C -->|released before pulled far enough| W3[Handle springs back, shredder stays off]
```

- Wrong actions handled:
  - Lever pulled with nothing inside: nothing happens, buzz and red light.
  - Wrong object in the shredder: the item is rejected and ejected, red light.
  - Lever released before it is pulled far enough: it springs back and the shredder stays off.
- Implementation (sequence controller + scripts): `MomentController`, `StepReporter` (grab, socket and lever each report their step), `SocketTagCheck` on the shredder slot, `Feedback`. `PullHandle` (Common) locks the lever handle to one axis, tracks the pull distance against a serialized threshold, springs back on release and fires `OnActivated` (success), `OnReleasedTooEarly` and `OnReleasedLocked` (wrong actions). It stays locked until an item is in the shredder slot.
  
-  Differences from Job Simulator / known issues:
 Simplified shredder behaviour.
  Only one valid item is accepted.

## M3: Cash register (Store clerk)

- Goal / end state: Bag the item, give the bag to the customer and take the money. The moment ends when the register button has been pressed.
- Moment timestamp in reference video: 1:09:27–1:10:36

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up an item from the counter | 1:09:27 | Grab & throw | Grip | 0 | -- |
| 2 | Place the item in the bag | 1:09:30 | Socket / place | Grip + release | 1 |  sound, customer yellow |
| 3 | Give the customer their bag | 1:10:31 | Socket / place | Grip + release in the hand zone | 2 | sound |
| 4 | Press the register button to take the money | 1:10:37 | Press / push | Poke / trigger | 3 | Button press, register sound, customer green |

- Flow diagram:

```mermaid
flowchart TD
    A[1 Pick up item] --> B[2 Put item in bag]
    B --> C[3 Give bag to customer]
    C --> D[4 Press register button]
    D --> E[Moment complete]
    B -->|wrong object in bag| W1[Item rejected]
    C -->|bag is empty| W2[Customer refuses: waits for the item]
    A -->|register pressed too early| W3[nothing happens]
```

- Wrong actions handled:
  - Register pressed before the customer has the bag: nothing happens.
  - Wrong object put in the bag: the bag rejects it.
  - wrong object handed to the customer: the customer refuses it.
- Implementation (sequence controller + scripts): `MomentController`, `StepReporter`, `SocketTagCheck` on the bag and the customer's hand, `Feedback`.
  
-  Differences from Job Simulator / known issues:
 Simplified customer interaction.
 Uses socket zones instead of full hand animations.

## Interaction types used

M1: Grab & throw, Hinged or sliding parts, Socket / place, Combine / transform · M2: Grab & throw, Socket / place, Lever, knob, dial, Combine / transform · M3: Grab & throw, Socket / place, Press / push · Total distinct: 6

## Third-party assets and AI use

- No third-party assets were used.

AI tools (Claude) were used to research implementation approaches and assist with scripts development.

The PullHandle script received significant AI assistance after multiple unsuccessful implementation attempts. the pullhandle script reviewed, tested, integrated into the project by me, and is understood well enough to explain in the project video.
