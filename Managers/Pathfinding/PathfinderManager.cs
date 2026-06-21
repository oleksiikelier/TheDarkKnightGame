using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace TheDarkKnight.Managers.Pathfinding;


/// <summary>
/// The PathfinderManager, it uses a worker Thread to offload the Pathfinding to not block the game loop.
/// </summary>
public class PathfinderManager{
    // the Pathfinder generated this Update.
    private Pathfinder _currentFramePathfinder;
    // Each Object (id) should only request a pathfinding operation at once.
    private ConcurrentDictionary<int, byte> _idsWithPathInQueue;
    private ConcurrentQueue<PathfindingRequest> _requestQueue;

    private Task _workerTask;

    private bool drawDebug = false;

    public PathfinderManager() {
        _idsWithPathInQueue = [];
        _workerTask = Task.Run(() => WorkerProcess());
        _requestQueue = new ConcurrentQueue<PathfindingRequest>();
        GameGlobals._debugConsole.Add("debugpathfinder", "Draws debug Info for the IllegalArea", () => drawDebug = !drawDebug);
    }

    /// <summary>
    /// Updates the underlying pathfinder Object.
    /// </summary>
    public void Update() {
        _currentFramePathfinder = new Pathfinder();
        if (_workerTask.IsFaulted) {
            Console.WriteLine("Worker Task for Pathfinding died!");
            Console.WriteLine(_workerTask.Exception);
        }
    }

    /// <summary>
    /// Draws the currentPathfinders Debug Information
    /// </summary>
    public void Draw() {
        if (_currentFramePathfinder is null) return;
        _currentFramePathfinder.drawDebug = drawDebug;
        _currentFramePathfinder.DebugDraw();
    }

    /// <summary>
    /// Enqueues the Requested Pathfinding Operation to the Worker Thread,
    ///  which calls the given callback with the path once it finished the computation.
    /// Limits the Number of allowed requests from each Object Id to one!
    /// </summary>
    /// <param name="id"> Object Id which requested, only one request per id allowed </param>
    /// <param name="start"> start Position of the requested path</param>
    /// <param name="end"> end Position of the requested path</param>
    /// <param name="callback"> callback once the path was computed</param>
    /// <returns></returns>
    public bool findPathFromTo(int id, Vector2 start, Vector2 end, Action<Path> callback) {
        if (_idsWithPathInQueue.ContainsKey(id)) {
            // Console.WriteLine(id + " is in queue --------- so it gets interrupted ");
            return false;
        }
        _idsWithPathInQueue.GetOrAdd(id, 0);
        _requestQueue.Enqueue(new PathfindingRequest(id, start, end, callback));
        // Console.WriteLine($"Request for {id} successfully enqueued!");
        return true;
    }

    private void WorkerProcess() {
        for (;;) {
            if (_currentFramePathfinder is null) {
                Thread.Sleep(10);
                continue; // Don't dequeue requests if no pathfinder exists yet
            }

            if (_requestQueue.TryDequeue(out var request)) {
                // Console.WriteLine($"Processing request {request.id}");

                // REMOVE THE ID FIRST TO PREVENT PERMANENT BLOCKING
                if (_idsWithPathInQueue.Remove(request.id, out var _)) {
                    // Console.WriteLine($"Removed {request.id} from queue before pathfinding");

                    var path = _currentFramePathfinder.findPathFromTo(request.start, request.end);
                    // Console.WriteLine($"Path found for {request.id}: " + (path != null));
                    request.callback(path);
                } else {
                    // Console.WriteLine("Failed to remove from queue: " + request.id);
                }
            } else {
                Thread.Sleep(10);
            }
        }
    }


    private record PathfindingRequest(int id, Vector2 start, Vector2 end, Action<Path> callback); 
}