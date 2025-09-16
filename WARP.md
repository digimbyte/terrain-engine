# WARP.md

This file provides guidance to WARP (warp.dev) when working with code in this repository.

## Project Overview

This is **TerrainEngineOS**, a Unity 3D voxel terrain engine project built with Unity 6000.2.2f1. The engine supports multiple terrain generation algorithms including Marching Cubes, Transvoxel, Surface Nets, Hexagonal, and TopDown 2D approaches, with a focus on procedural world generation using noise-based systems.

## Unity Development Commands

This is a Unity project, so development is primarily done through the Unity Editor GUI. Key Unity operations:

- **Open Project**: Open Unity Hub → Add project from disk → Select `P:\TerrainEngine\TerrainEngineOS`
- **Build Project**: File → Build Settings → Build (platform-specific builds)
- **Play Mode**: Click Play button in Unity Editor or Ctrl+P
- **Package Management**: Window → Package Manager (manages Unity packages in `Packages/manifest.json`)

**Important**: Never run build commands from terminal - use Unity Editor exclusively for builds and testing.

## Architecture Overview

### Core Engine Structure

The engine follows a modular architecture with these key components:

1. **TerrainManager** - Abstract base class managing the entire terrain system
   - Handles initialization phases: `INITIALIZING → INIT_MANAGER → INIT_PROCESSORS → STARTING_PROCESSORS → STARTING → STARTED → LOADED`
   - Manages blocks, server, processors, and rendering pipeline
   - Location: `Assets/TerrainEngine/Scripts/Terrain/TerrainManager.cs`

2. **Terrain Engine Implementations**:
   - **TransvoxelManager**: Advanced LOD-based voxel engine with octree optimization
   - **MarchingManager**: Traditional marching cubes implementation
   - **SurfaceNetsManager**: Dual-contouring alternative
   - **HexagonalManager**: Hexagonal grid-based terrain
   - **TopDownManager**: 2D terrain system

3. **Block System**:
   - **TerrainBlock**: Base terrain chunk container
   - **TerrainContainer**: Manages collection of terrain blocks
   - **TerrainBuilder**: Handles mesh generation and threading

4. **Processor Architecture**:
   - **IBlockProcessor**: Interface for modular terrain processors
   - Processors handle specific generation aspects (biomes, structures, fluids, etc.)
   - Priority-based execution system with dependency management

### Key Directories

- `Assets/TerrainEngine/` - Core engine code
  - `Engines/` - Different terrain generation algorithms (Transvoxel, Marching Cubes, etc.)
  - `Scripts/` - Shared terrain management classes
  - `Editor/` - Unity Editor integration and tools
  - `Addons/` - Optional engine extensions and features

- `Assets/TerrainEngineAddons/` - Extended functionality and utilities
  - `Scripts/` - Helper components and tools
  - `Assets/` - Art assets, shaders, prefabs

- `Assets/StarterAssets/` - Unity's standard controller and camera systems

### Noise System

The engine uses XML-based noise configuration for procedural generation:
- **BiomesSimple.txt**: Visual node-graph system for terrain generation
- Supports multiple noise types: FastNoise, RidgedMultifractal, Gabor noise
- Biome selection system with desert/mountain variants
- Configurable via visual node editor

### Threading and Performance

- **ActionProcessor**: Multi-threaded execution system
- **ThreadManager**: Manages Unity main thread vs background workers  
- **LOD System**: Level-of-detail management for performance optimization
- **Memory Management**: Custom allocators and pooling systems

### Voxel and Block Management

- **BlockManager**: Static voxel type definitions (Grass, Dirt, Stone, etc.)
- **VoxelInformation**: Metadata for different voxel types
- **IVoxelPalette**: Voxel material and rendering configuration
- Support for fluid simulation, physics, and custom voxel behaviors

## Development Workflow

### Working with Terrain Engines

1. **Engine Selection**: Choose appropriate engine type based on needs:
   - Transvoxel: High-performance with LOD support
   - Marching Cubes: Traditional, stable implementation
   - Surface Nets: Smooth surfaces, good for organic terrain

2. **Processor Development**: 
   - Inherit from `IBlockProcessor`
   - Implement `Generate()` method for terrain modification
   - Set appropriate `Priority` for execution order
   - Register with TerrainManager for automatic processing

3. **Custom Voxel Types**: 
   - Add new types to `BlockManager` static definitions
   - Configure in voxel palette system
   - Update noise generation logic if needed

### Testing and Debugging

- Use Unity's built-in profiler for performance analysis
- Enable `DrawLogs` on TerrainManager for detailed logging
- Scene debugging available in `Assets/TerrainEngine/Addons/Scenes/StandardExample.unity`
- Monitor terrain loading states through `LoadingStates` enum progression

### Server/Client Architecture

The engine supports both local and networked terrain:
- **TerrainWorldServer**: Server-side terrain management
- **ITerrainNetworkInterface**: Network abstraction layer  
- **TerrainObjectServer**: Manages client connections and terrain synchronization
- Local development typically uses `LocalTerrainObjectServer`

## Common Issues and Solutions

- **Performance**: Ensure proper LOD settings and chunk optimization enabled
- **Memory**: Monitor `MemoryAllocator` usage, especially in standalone builds
- **Threading**: All terrain generation runs on background threads; UI updates only on main thread
- **Biome Configuration**: Modify `BiomesSimple.txt` for different terrain types and noise parameters

## Package Dependencies

Key Unity packages (see `Packages/manifest.json`):
- **Universal Render Pipeline** (17.2.0) - Rendering system
- **Cinemachine** (2.10.4) - Camera management
- **Input System** (1.14.2) - Modern input handling
- **Burst Compiler** (1.8.24) - High-performance math operations
- **Mathematics** (1.3.2) - Unity math library for voxel calculations

## Repository structure (high level)

- Root
  - Assets/
    - TerrainEngine/
      - Engines/ — algorithm implementations and managers
        - Hexagonal/, MarchingCubes/, SurfaceNets/, TopDown/, Transvoxel/, Voxel2D/, Voxels/
      - Scripts/ — core runtime systems
        - Terrain/ — TerrainManager, TerrainContainer, TerrainBuilder, TerrainBlock, raycaster
        - Processors/ — IBlockProcessor modules (biomes, fluids, objects, etc.)
        - Palette/, Network/, Actions/, Camera/, Core/, Graphics/, Modificators/, TerrainObjectScripts/
      - Shared/ — cross‑cutting infrastructure
        - Threading/ — ActionThread, ThreadManager, actions (ExecuteAction, groups)
        - Utils/ — data structures (SList), logging, helpers, memory
        - LibNoise/ — noise modules and modifiers
        - Datas/, Generators/, Server/, TerrainOperators/
      - Addons/ — optional systems (ConstructionKit, Fluids, PathFinding, ProceduralTerrain, VoxelPhysics, UnityTerrainConverter, etc.)
      - Tools/ — input/touch, modify tools
      - Shaders/, Materials/, Example/, Editor/
    - TerrainEngineAddons/ — additional assets and helper scripts
    - Standard Assets/ — legacy samples (partially modernized for Unity 6)
    - StarterAssets/ — Unity controller packages and scenes
    - _Scene/ — demo/test scenes (e.g., NewDemo.unity, TestBed*.unity)
  - Packages/ — Unity package manifest and lock
  - ProjectSettings/ — Unity project settings (ProjectVersion: 6000.2.2f1)
  - UserSettings/

## Key scenes

- _Scene/NewDemo.unity — active demo where current runtime warnings were observed
- TerrainEngine/Addons/Scenes/StandardExample.unity — baseline engine example
- StarterAssets/*/Scenes/Playground.unity — controller demos

## Known runtime warnings

- MeshCollider zero‑vertex meshes encountered in NewDemo; see error.md for full traces.
  - Likely arises when a chunk produces an empty mesh; consider skipping collider enable/build when vertex count == 0.
