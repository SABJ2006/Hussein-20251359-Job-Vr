# VRP A1: Job Simulator Interaction Moments

Student: Hussein, 20251359
Unity version: 6.3.7
Video: [TODO: link or Video/VRP_A1_<Surname>.mp4]
Video chapters: M1 00:00 · M2 [TODO mm:ss] · M3 [TODO mm:ss]

Reference video: Job Simulator, Full Game Walkthrough, No Commentary (99TH VR)

## How to test

1. Open UnityProject/ in Unity 6.3.7
2. Open Assets/_Project/Scenes/M1_FoodMaking.unity (also M2_Shredder.unity, M3_CashRegister.unity)
3. Press Play (XR Device Simulator is in the scene) / or build to Quest
4. Controls: [TODO: XR Device Simulator keys for moving, grab, trigger, and pressing the buttons]
5. Reset: Reset button in the scene to reset the moment

## M1: Food making (Gourmet chef)

- Goal / end state: Cook the ordered food item and put it on the tray. The moment ends when the cooked item is on the tray.
- Moment timestamp in reference video: 33:32–34:09

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | See the order of the food | 33:32 | UI in world | Look / hover at the order ticket | — | Ticket highlights, sound |
| 2 | Pick up the food item | 33:48 | Grab & throw | Grip | 1 | Item highlight, sound |
| 3 | Place the item on the grill and wait until grilled (don't over grill) | 33:51 | Socket / place + Combine / transform | Grip + release, then wait | 2 | Snap sound, colour changes raw → cooked |
| 4 | Place the cooked item on the tray | 34:09 | Socket / place | Grip + release | 3 (item cooked) | Snap sound, green light, completion sound |

- Flow diagram:

```mermaid
flowchart TD
    A[1 See order] --> B[2 Pick up food]
    B --> C[3 Place on grill, wait to cook]
    C -->|removed while cooked| D[4 Place on tray]
    C -->|left too long| W1[Over grilled: item burns, buzz + red]
    W1 --> R[Reset moment]
    B -->|tray before grill| W2[Wrong order: error feedback]
    W2 --> R
    D --> E[Moment complete]
```

- Wrong actions handled:
  - Over grilled: item turns black, buzz sound and red light. The player must reset.
  - Wrong order (for example putting the food on the tray before it is cooked): error feedback and the moment restarts.
- Implementation (sequence controller + scripts): `MomentController` (Common) holds the step list and unlocks each step in order. `StepReporter` on each interactable reports its step index through XRI events. `Grill` runs the cook and burn timers. `SocketTagCheck` accepts only the right item on the grill and tray. `Feedback` plays a sound and a colour flash for each step.
- Differences from Job Simulator / known issues: [TODO: for example one item instead of several, grey-box art]

## M2: Shredder (Office worker)

- Goal / end state: Shred an item. The moment ends when the item has been shredded and disappears.
- Moment timestamp in reference video: 25:26–25:32 [TODO: confirm the end of the moment]

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up an item from the set to shred | 25:26 | Grab & throw | Grip | — | Item highlight, sound |
| 2 | Put the item into the shredder | 25:32 | Socket / place | Grip + release | 1 | Snap sound, light on |
| 3 | Pull the lever | 25:30 | Lever, knob, dial | Grip + pull | 2 | Lever click, haptic/sound |
| 4 | The item is shredded and disappears | [TODO] | Combine / transform | None (machine response) | 3 | Shred sound, item disappears, completion light |

[TODO: check the video. The lever (25:30) comes before the item is put in (25:32) in my notes, but the lever must only work once an item is inside.]

- Flow diagram:

```mermaid
flowchart TD
    A[1 Pick up item] --> B[2 Put item in shredder]
    B --> C[3 Pull lever]
    C --> D[4 Item shredded]
    D --> E[Moment complete]
    A -->|lever pulled with nothing inside| W1[Nothing happens: buzz + red light]
    B -->|wrong object| W2[Item rejected and ejected]
```

- Wrong actions handled:
  - Lever pulled with nothing inside: nothing happens, buzz and red light.
  - Wrong object in the shredder: the item is rejected and ejected, red light.
- Implementation (sequence controller + scripts): `MomentController`, `StepReporter` (grab, socket and lever each report their step), `SocketTagCheck` on the shredder slot, `Feedback`.
- Differences from Job Simulator / known issues: [TODO]

## M3: Cash register (Store clerk)

- Goal / end state: Bag the item, give the bag to the customer and take the money. The moment ends when the register button has been pressed.
- Moment timestamp in reference video: 1:09:27–1:10:36

| # | Step | Timestamp | Interaction type | Player input | Requires | Feedback |
|---|------|-----------|------------------|--------------|----------|----------|
| 1 | Pick up an item from the counter | 1:09:27 | Grab & throw | Grip | — | Item highlight, sound |
| 2 | Place the item in the bag | 1:09:30 | Socket / place | Grip + release | 1 | Snap sound, bag highlight |
| 3 | Give the customer their bag | 1:10:31 | Socket / place | Grip + release in the hand zone | 2 | Customer reaction, sound |
| 4 | Press the register button to take the money | 1:10:36 | Press / push | Poke / trigger | 3 | Button press, register sound, completion light |

- Flow diagram:

```mermaid
flowchart TD
    A[1 Pick up item] --> B[2 Put item in bag]
    B --> C[3 Give bag to customer]
    C --> D[4 Press register button]
    D --> E[Moment complete]
    B -->|wrong object in bag| W1[Item rejected]
    C -->|bag is empty| W2[Customer refuses: waits for the item]
    A -->|register pressed too early| W3[Error beep + red light, no money]
```

- Wrong actions handled:
  - Register pressed before the customer has the bag: error beep and red light, no money added.
  - Wrong object put in the bag: the bag rejects it.
  - Bag handed over empty: the customer refuses it.
- Implementation (sequence controller + scripts): `MomentController`, `StepReporter`, `SocketTagCheck` on the bag and the customer's hand, `Feedback`.
- Differences from Job Simulator / known issues: [TODO]

## Interaction types used

M1: UI in world, Grab & throw, Socket / place, Combine / transform · M2: Grab & throw, Socket / place, Lever, knob, dial, Combine / transform · M3: Grab & throw, Socket / place, Press / push · Total distinct: 6

## Third-party assets and AI use

- [TODO: free assets such as sounds and models, with source and use]
