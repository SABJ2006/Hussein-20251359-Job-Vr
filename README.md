# VRP A1: Job Simulator Interaction Moments

Student: Hussein Taha, 20251359
Unity version: 6.3.7
Video: Video/VRP_A1_HusseinTaha.mp4
Video chapters: M1 00:00 · M2 04:45 · M3 06:53

Reference video: [Job Simulator, Full Game Walkthrough, No Commentary (99TH VR)](https://www.youtube.com/watch?v=1KsLr6pQzdo)

## How to test

1. Open UnityProject/ in Unity 6.3.7
2. Open Assets/_Project/Scenes/M1_Hussein.unity (also M2_Hussein.unity, M3_Hussein.unity)
3. Press Play (XR Device Simulator is in the scene) / or build to Quest
4. Controls: WASD to move and right mouse button to look around, G to interact with things in the scene
5. Reset: point at the Reset button in the scene and press G to reset the moment

## M1: Food making (Gourmet chef)

- Goal / end state: Cook the ordered food item and put it on the tray. The moment ends when the cooked item is on the tray.
- Moment timestamp in reference video: 33:19–34:09

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up the order ticket and read the order | 33:19 | Grab & throw | Grip | 0 | -- |
| 2 | Open the cabinet to get the food (slide the door open) | 33:44 | Hinged or sliding parts | Grip + slide the door | 1 | Door opened, food unlocked and visible |
| 3 | Pick up the food item | 33:48 | Grab & throw | Grip | 2 (cabinet open) | -- |
| 4 | Place the item on the grill and wait until grilled (don't over grill) | 33:50 | Socket / place + Combine / transform | Grip + release, then wait | 3 | Item colour changes raw → cooked, cooked sound plays, grill button turns yellow. Left longer: item turns burnt (black), burnt sound plays, button turns red |
| 5 | Place the cooked item on the tray | 34:09 | Socket / place | Grip + release | 4 (item cooked) | Completion sound, button turns green |

- Flow diagram:

```mermaid
flowchart TD
    A[1 Grab order ticket] --> B[2 Open cabinet]
    B --> C[3 Pick up food]
    C --> G[4 Place on grill, wait to cook]
    G -->|removed while cooked| D[5 Place on tray]
    G -->|left too long| W1[Over grilled: item turns black, sound, button turns red]
    W1 -->|put back on grill| G
    W1 -->|burnt item on tray| W3[Tray rejects it: red light stays on]
    C -->|tray before cooked| W2[Tray rejects it]
    W2 --> G
    D --> E[Moment complete]
```

- Wrong actions handled:
  - Food grabbed before the cabinet is open: the food is not reachable (the food is locked until the door is slid open).
  - Over grilled: the item turns black (burnt), a sound plays and the grill button turns red. The player must reset or put the item back on the grill.
  - Burnt item put on the tray: the tray does not let it in and the red light stays on.
  - Raw item put on the tray (before it is cooked): the tray does not accept it (the food has to be cooked first), a wrong-action sound plays and the button turns red.
- Implementation (sequence controller + scripts): `MomentController` (Common) holds the step list and unlocks each step in order. `StepReporter` on each interactable reports its step index through XRI events. `SlideDoor` (door slides along one axis between limits, latches open, fires `OnOpened` past a serialized distance). `Grill` runs the cook and burn timers. `SocketTagCheck` accepts only the right item on the grill and tray. `Feedback` plays a sound and a colour flash for most steps.
- Differences from Job Simulator / known issues:
  - Simplified to one food item instead of multiple ingredients.
  - Uses basic placeholder geometry instead of detailed models.

## M2: Shredder (Office worker)

- Goal / end state: Shred an item. The moment ends when the lever is pulled with an item inside and the shredder finishes (completion sound, green button).
- Moment timestamp in reference video: 25:26–25:35

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up an item from the set to shred | 25:26 | Grab & throw | Grip | 0 | ---  |
| 2 | Put the item into the shredder | 25:32 | Socket / place | Grip + release | 1 | Sound plays, the item disappears into the shredder, shredder button turns yellow |
| 3 | Pull the lever handle and let go to start the shredder | 25:30 | Lever, knob, dial | Grip + pull, then release | 2 (item inside) | Handle returns to its original place after pulling it. Only works with an item inside |
| 4 | The shredder finishes shredding the item | 25:35 | Combine / transform | None (machine response) | 3 | Completion sound, button turns green |

Note on order: in the reference video the lever is pulled (25:30) before the item is put in (25:32). In my build the lever is locked until an item is in the shredder so you can't complete the last step before putting an item in the shredder, so the order is item first, then lever. This keeps the dependency (lever requires item).

- Flow diagram:

```mermaid
flowchart TD
    A[1 Pick up item] --> B[2 Put item in shredder]
    B --> C[3 Pull lever]
    C --> D[4 Item shredded]
    D --> E[Moment complete]
    A -->|lever pulled with nothing inside| W1[Lever locked: nothing happens]
    B -->|wrong object| W2[Item rejected and ejected: wrong sound, button turns red]
    C -->|released before pulled far enough| W3[Handle springs back, nothing happens]
```

- Wrong actions handled:
  - Lever pulled, or just grabbed, with nothing inside: nothing happens (the lever is locked), no sound and no colour change.
  - Wrong object in the shredder: the item is rejected and ejected, a wrong-action sound plays and the button turns red.
  - Lever released before it is pulled far enough: it springs back and nothing happens, the shredder stays off.
- Implementation (sequence controller + scripts): `MomentController`, `StepReporter` (grab, socket and lever each report their step), `SocketTagCheck` on the shredder slot, `Feedback`. `PullHandle` (Common) locks the lever handle to one axis, tracks the pull distance against a serialized threshold, springs back on release and fires `OnActivated` (success), `OnReleasedTooEarly` and `OnReleasedLocked` (wrong actions). It stays locked until an item is in the shredder slot.
- Differences from Job Simulator / known issues:
  - Simplified shredder behaviour.
  - Only one valid item is accepted.
  - The item disappears as soon as it is put in the shredder, not when the lever is pulled.

## M3: Cash register (Store clerk)

- Goal / end state: Bag the item, give the bag to the customer and take the money. The moment ends when the register button has been pressed.
- Moment timestamp in reference video: 1:09:27–1:10:31

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up an item from the counter | 1:09:27 | Grab & throw | Grip | 0 | -- |
| 2 | Place the item in the bag | 1:09:30 | Socket / place | Grip + release | 1 | Sound plays, customer turns yellow |
| 3 | Give the customer their bag | 1:10:31 | Socket / place | Grip + release in the hand zone | 2 | Customer stays yellow |
| 4 | Press the register button to take the money | 1:10:29 | Press / push | Poke / trigger | 3 | Completion sound, customer turns green |

Note on order: In the reference video the register is opened by pulling a lever at 1:10:29 before the customer interaction is fully completed, and the money is then collected. In my build, the register button is locked until the bag has been handed to the customer. This means the order is bag item → give bag to customer → press register button, rather than allowing the register interaction earlier. This keeps the dependency (the register can only be used after the customer has received the bag).

- Flow diagram:

```mermaid
flowchart TD
    A[1 Pick up item] --> B[2 Put item in bag]
    B --> C[3 Give bag to customer]
    C --> D[4 Press register button]
    D --> E[Moment complete]
    B -->|wrong object in bag| W1[Item rejected: wrong sound, customer turns red]
    C -->|wrong object handed over| W2[Customer refuses it: wrong sound, customer turns red]
    A -->|register pressed with no bag handed over| W3[Nothing happens]
```

- Wrong actions handled:
  - Register pressed with no item in the bag, or before the bag is handed to the customer: nothing happens, no sound and no colour change.
  - Wrong object put in the bag: the bag rejects it, the customer turns red and a wrong-action sound plays.
  - Wrong object put in the customer's hand zone: the customer turns red and a wrong-action sound plays.
- Implementation (sequence controller + scripts): `MomentController`, `StepReporter`, `SocketTagCheck` on the bag and the customer's hand, `Feedback`.
- Differences from Job Simulator / known issues:
  - Simplified customer interaction.
  - Uses socket zones instead of full hand animations.
  - In the reference video the register is opened by pulling a lever (1:10:29). In my build the register interaction is simplified to a button press and is locked until the customer has received the bag.

## Interaction types used

M1: Grab & throw, Hinged or sliding parts, Socket / place, Combine / transform · M2: Grab & throw, Socket / place, Lever, knob, dial, Combine / transform · M3: Grab & throw, Socket / place, Press / push · Total distinct: 6

## Third-party assets and AI use
- Sound effects: royalty-free, from [Pixabay](https://pixabay.com/), used for step, wrong-action and completion feedback in M1–M3.
- AI (Claude): used to research implementation approaches and help with script development. The `PullHandle` script ( used in M2) received significant AI help after several unsuccessful attempts of mine. I reviewed, tested and integrated it, and I explain its funcation in the video.
