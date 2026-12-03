# Monster Atelier — Pack 01

10 characters, 80 animation sequences.

Skeleton, Dragon, Ghost, Dog, Cat, Zombie, Elephant, Chicken, Slime, Turtle.

Each character includes a transparent PNG atlas, JSON frame/animation mapping and one static Idle PNG. Animations: Idle, Happy, Cry, Walk, Attack, Jump, Hit, Death. Frame counts: 6/6/6/8/6/6/8/8. All atlases use the same 8-column × 8-row layout with 320px cells, 16px transparent gutters and a fixed pivot. Some cells are intentionally unused.

## Unity slicing

Import the atlas as Sprite (2D and UI), Sprite Mode Multiple. Slice by 320 × 320 pixel cell size. Use custom normalized pivot (0.5, 0.15), which corresponds to source pivot (160,272) measured from the top-left of a cell. Use the same Pixels Per Unit for all characters. The JSON uses zero-based rows from the top; Unity rectangles use bottom-left coordinates, so a row's pixel Y is atlasHeight - (row + 1) × 320. Do not create animation frames from unused cells.

Unity-import.csv lists row, frame count, FPS and loop flags for every animation. Use each JSON sequence for the exact frame order: Idle includes a forward/backward breath cycle. Walk uses fixed Idle artwork with alternating controlled foot motion; Ghost hovers with its arms unchanged; Slime glides with a gentle volume-preserving squash. Death is a one-shot with a held final pose until a game-controlled respawn.

This archive contains PNGs and animation metadata. The local Monster Atelier provides live previews and a test playground.
