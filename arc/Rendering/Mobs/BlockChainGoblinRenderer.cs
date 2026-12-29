using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Monsters.Goblins;
using ArcTwilightForest.Rendering.Projectiles;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class BlockChainGoblinRenderer : ForestHumanoidRenderer
{
    private const float Shadow = 0.4f;
    private const int Links = 4;
    private const float BlockEyes = 0.6375f;

    private readonly SpikedBallModel _ball = new();

    internal BlockChainGoblinRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher,
        new BlockChainGoblinModel(), Shadow, "blockgoblin")
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        base.Render(entity, x, y, z, yaw, partialTick);
        var goblin = (BlockChainGoblin)entity;
        Vector3d block = goblin.SpikedBlock.OldPosition +
                         (goblin.SpikedBlock.Position - goblin.SpikedBlock.OldPosition) * partialTick;
        float blockX = (float)(block.X - (goblin.Xo + (goblin.X - goblin.Xo) * partialTick));
        float blockY = (float)(block.Y - (goblin.Yo + (goblin.Y - goblin.Yo) * partialTick));
        float blockZ = (float)(block.Z - (goblin.Zo + (goblin.Z - goblin.Zo) * partialTick));
        BindTexture(SpikedBallModel.Texture);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        DrawBall(blockX, blockY, blockZ, goblin.GetChainAngle(partialTick));
        if (goblin.IsAlive())
            DrawChain(goblin.GetEyeHeight(), blockX, blockY + BlockEyes - goblin.GetEyeHeight(), blockZ);
        GlStateManager.PopMatrix();
    }

    private void DrawBall(float x, float y, float z, float yaw)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        GlStateManager.Rotatef(-yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
        _ball.DrawBall();
        GlStateManager.PopMatrix();
    }

    private void DrawChain(float eyes, float x, float y, float z)
    {
        for (int i = 0; i < Links; ++i)
        {
            float share = i / (float)Links;
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(x * share, eyes + y * share * 0.5f, z * share);
            GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
            _ball.DrawLink();
            GlStateManager.PopMatrix();
        }
    }
}
