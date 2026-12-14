# Pathfinding

Finds walking paths on the map for agents.

| File                 | Purpose                                                                                                                                                         |
|----------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `PathComponents`     | `PathRequest` (start, goal), `PathResult` (status) and the `PathWaypoint` buffer: everything an agent needs to ask for a path and read the answer.              |
| `PathAgentAuthoring` | Put on an agent prefab to add those components.                                                                                                                 |
| `PathfindingSystem`  | Answers all open requests each frame in a parallel Burst job and turns the cell path into waypoints (only the cells where the path turns, then the exact goal). |
| `GridAStar`          | A* over the 1 m map cells, 8 directions, no corner cutting, using the map's movement costs. Can also be called directly from any job.                           |
| `CellHeap`           | The priority queue (binary heap) used as the A* open set.                                                                                                       |

Assembly: `HighProject.Pathfinding` (uses `HighProject.Map`).

## Use from an agent
```csharp
// Ask (for example when entering a walk state):
request.Start = transform.Position.xz;
request.Goal = target.xz;
result.Status = PathStatus.Pending;
requestEnabled.ValueRW = true;   // EnabledRefRW<PathRequest>, or SetComponentEnabled<PathRequest>

// Later, once result.Status == PathStatus.Found: walk to waypoints[result.NextWaypoint] and increase
// NextWaypoint on arrival. NPCWalkState does exactly this.
```
Positions are map metres: `x` is the scene's x, `y` is the scene's z.

## Later
Large searches across the whole map are the expensive part. The plan is hierarchical A*: split the map into
blocks, precompute paths between block borders, search over blocks first and use `GridAStar` only for the
short pieces inside a block.

## Origin
New for this project. A* and the binary heap are textbook algorithms.
