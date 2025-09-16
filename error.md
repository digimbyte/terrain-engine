# error.md

This document tracks current runtime/editor issues observed in this project. Update as you fix them to keep a running log.

Last updated: 2025-09-16T10:56:48Z

## MeshCollider warnings (Scene: NewDemo)

Unity warns when a MeshCollider is assigned a mesh with zero vertices. These were observed while building chunks during Transvoxel terrain updates.

Example traces:

- This Mesh Collider is attached to GameObject at path '(Pool)/2079:(32.00, 0.00, -16.00)' with Mesh '2079:(32.00, 0.00, -16.00)' in Scene 'NewDemo', but the mesh doesn't have any vertices.
  UnityEngine.GameObject:SetActive (bool)
  TerrainEngine.TerrainContainer:GetChunk (bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainContainer.cs:169)
  TerrainEngine.TerrainBlock:CheckChunkGameObject (int,TerrainChunkScript&,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:650)
  TerrainEngine.TerrainBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:811)
  TerrainEngine.TransvoxelBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Engines/Transvoxel/Core/TransvoxelBlock.cs:101)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:BuilChunk (ActionThread,TerrainEngine.TerrainBuilder/TerrainBlockBuilder,TerrainEngine.ChunkGenerateInfo&) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:304)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:149)
  TerrainEngine.TerrainBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:632)
  ExecuteAction:OnExecute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/ExecuteAction.cs:29)
  TerrainEngine.IAction:Execute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/IAction.cs:34)
  ActionThread:Execute (int) (at Assets/TerrainEngine/Shared/Threading/ActionThread.cs:148)
  ActionProcessor:LateUpdate () (at Assets/TerrainEngine/Utils/Threading/ActionProcessor.cs:145)

- This Mesh Collider is attached to GameObject at path '(Pool)/2111:(32.00, 16.00, -16.00)' with Mesh '2111:(32.00, 16.00, -16.00)' in Scene 'NewDemo', but the mesh doesn't have any vertices.
  UnityEngine.GameObject:SetActive (bool)
  TerrainEngine.TerrainContainer:GetChunk (bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainContainer.cs:169)
  TerrainEngine.TerrainBlock:CheckChunkGameObject (int,TerrainChunkScript&,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:650)
  TerrainEngine.TerrainBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:811)
  TerrainEngine.TransvoxelBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Engines/Transvoxel/Core/TransvoxelBlock.cs:101)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:BuilChunk (ActionThread,TerrainEngine.TerrainBuilder/TerrainBlockBuilder,TerrainEngine.ChunkGenerateInfo&) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:304)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:149)
  TerrainEngine.TerrainBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:632)
  ExecuteAction:OnExecute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/ExecuteAction.cs:29)
  TerrainEngine.IAction:Execute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/IAction.cs:34)
  ActionThread:Execute (int) (at Assets/TerrainEngine/Shared/Threading/ActionThread.cs:148)
  ActionProcessor:LateUpdate () (at Assets/TerrainEngine/Utils/Threading/ActionProcessor.cs:145)

- This Mesh Collider is attached to GameObject at path '(Pool)/1087:(16.00, 16.00, -16.00)' with Mesh '1087:(16.00, 16.00, -16.00)' in Scene 'NewDemo', but the mesh doesn't have any vertices.
  UnityEngine.GameObject:SetActive (bool)
  TerrainEngine.TerrainContainer:GetChunk (bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainContainer.cs:169)
  TerrainEngine.TerrainBlock:CheckChunkGameObject (int,TerrainChunkScript&,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:650)
  TerrainEngine.TerrainBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:811)
  TerrainEngine.TransvoxelBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Engines/Transvoxel/Core/TransvoxelBlock.cs:101)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:BuilChunk (ActionThread,TerrainEngine.TerrainBuilder/TerrainBlockBuilder,TerrainEngine.ChunkGenerateInfo&) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:304)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:149)
  TerrainEngine.TerrainBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:632)
  ExecuteAction:OnExecute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/ExecuteAction.cs:29)
  TerrainEngine.IAction:Execute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/IAction.cs:34)
  ActionThread:Execute (int) (at Assets/TerrainEngine/Shared/Threading/ActionThread.cs:148)
  ActionProcessor:LateUpdate () (at Assets/TerrainEngine/Utils/Threading/ActionProcessor.cs:145)

- This Mesh Collider is attached to GameObject at path '(Pool)/1055:(16.00, 0.00, -16.00)' with Mesh '1055:(16.00, 0.00, -16.00)' in Scene 'NewDemo', but the mesh doesn't have any vertices.
  UnityEngine.GameObject:SetActive (bool)
  TerrainEngine.TerrainContainer:GetChunk (bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainContainer.cs:169)
  TerrainEngine.TerrainBlock:CheckChunkGameObject (int,TerrainChunkScript&,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:650)
  TerrainEngine.TerrainBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:811)
  TerrainEngine.TransvoxelBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Engines/Transvoxel/Core/TransvoxelBlock.cs:101)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:BuilChunk (ActionThread,TerrainEngine.TerrainBuilder/TerrainBlockBuilder,TerrainEngine.ChunkGenerateInfo&) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:304)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:149)
  TerrainEngine.TerrainBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:632)
  ExecuteAction:OnExecute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/ExecuteAction.cs:29)
  TerrainEngine.IAction:Execute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/IAction.cs:34)
  ActionThread:Execute (int) (at Assets/TerrainEngine/Shared/Threading/ActionThread.cs:148)
  ActionProcessor:LateUpdate () (at Assets/TerrainEngine/Utils/Threading/ActionProcessor.cs:145)

- This Mesh Collider is attached to GameObject at path '(Pool)/31:(0.00, 0.00, -16.00)' with Mesh '31:(0.00, 0.00, -16.00)' in Scene 'NewDemo', but the mesh doesn't have any vertices.
  UnityEngine.GameObject:SetActive (bool)
  TerrainEngine.TerrainContainer:GetChunk (bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainContainer.cs:169)
  TerrainEngine.TerrainBlock:CheckChunkGameObject (int,TerrainChunkScript&,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:650)
  TerrainEngine.TerrainBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:811)
  TerrainEngine.TransvoxelBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Engines/Transvoxel/Core/TransvoxelBlock.cs:101)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:BuilChunk (ActionThread,TerrainEngine.TerrainBuilder/TerrainBlockBuilder,TerrainEngine.ChunkGenerateInfo&) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:304)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:149)
  TerrainEngine.TerrainBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:632)
  ExecuteAction:OnExecute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/ExecuteAction.cs:29)
  TerrainEngine.IAction:Execute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/IAction.cs:34)
  ActionThread:Execute (int) (at Assets/TerrainEngine/Shared/Threading/ActionThread.cs:148)
  ActionProcessor:LateUpdate () (at Assets/TerrainEngine/Utils/Threading/ActionProcessor.cs:145)

- This Mesh Collider is attached to GameObject at path '(Pool)/2143:(32.00, 32.00, -16.00)' with Mesh '2143:(32.00, 32.00, -16.00)' in Scene 'NewDemo', but the mesh doesn't have any vertices.
  UnityEngine.GameObject:SetActive (bool)
  TerrainEngine.TerrainContainer:GetChunk (bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainContainer.cs:169)
  TerrainEngine.TerrainBlock:CheckChunkGameObject (int,TerrainChunkScript&,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:650)
  TerrainEngine.TerrainBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBlock.cs:811)
  TerrainEngine.TransvoxelBlock:Build (IMeshData,int,bool,bool,bool) (at Assets/TerrainEngine/Engines/Transvoxel/Core/TransvoxelBlock.cs:101)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:BuilChunk (ActionThread,TerrainEngine.TerrainBuilder/TerrainBlockBuilder,TerrainEngine.ChunkGenerateInfo&) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:304)
  TerrainEngine.TerrainBuilder/TerrainBlockBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:149)
  TerrainEngine.TerrainBuilder:UpdateUnity (ActionThread) (at Assets/TerrainEngine/Scripts/Terrain/TerrainBuilder.cs:632)
  ExecuteAction:OnExecute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/ExecuteAction.cs:29)
  TerrainEngine.IAction:Execute (ActionThread) (at Assets/TerrainEngine/Shared/Threading/Actions/IAction.cs:34)
  ActionThread:Execute (int) (at Assets/TerrainEngine/Shared/Threading/ActionThread.cs:148)
  ActionProcessor:LateUpdate () (at Assets/TerrainEngine/Utils/Threading/ActionProcessor.cs:145)

Suggested fix direction:
- In TerrainBlock.Build or TransvoxelBlock.Build, before enabling or assigning a MeshCollider, guard against meshes with vertexCount == 0; skip collider assignment/activation and optionally disable the GameObject.
- Alternatively, avoid creating chunk GameObjects when IMeshData reports zero vertices for both render and collision meshes.
