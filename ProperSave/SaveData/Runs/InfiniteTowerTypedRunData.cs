using ProperSave.Data;
using ProperSave.Utils;
using RoR2;

namespace ProperSave.SaveData.Runs
{
    public class InfiniteTowerTypedRunData : ITypedRunData
    {
        public int waveIndex;
        public RngData waveRng;
        public RngData enemyItemRng;
        public RngData safeWardRng;
        public int enemyItemPatternIndex;
        public InventoryData enemyInventory;

        internal static InfiniteTowerTypedRunData Create()
        {
            var run = Run.instance as InfiniteTowerRun;
            return new InfiniteTowerTypedRunData
            {
                waveIndex = run.waveIndex,
                waveRng = RngData.Create(run.waveRng),
                enemyItemRng = RngData.Create(run.enemyItemRng),
                // Same fallback as RunData.runRng when the stage was reached without Run.AdvanceStage
                safeWardRng = Saving.PreStageInfiniteTowerSafeWardRng ?? RngData.Create(run.safeWardRng),
                enemyItemPatternIndex = run.enemyItemPatternIndex,
                enemyInventory = InventoryData.Create(run.enemyInventory),
            };
        }

        void ITypedRunData.Load()
        {
            var run = Run.instance as InfiniteTowerRun;
            run._waveIndex = waveIndex;
            waveRng.LoadDataRef(ref run.waveRng);
            enemyItemRng.LoadDataRef(ref run.enemyItemRng);
            safeWardRng.LoadDataRef(ref run.safeWardRng);
            run.enemyItemPatternIndex = enemyItemPatternIndex;
            enemyInventory.LoadInventory(run.enemyInventory);
        }

        internal static InfiniteTowerTypedRunData Read(ReaderContext context)
        {
            var data = new InfiniteTowerTypedRunData();
            var reader = context.Reader;
            var version = context.Version;

            data.waveIndex = version > 1 ? reader.ReadPackedInt32() : reader.ReadInt32();
            data.waveRng = RngData.Read(context);
            data.enemyItemRng = RngData.Read(context);
            data.safeWardRng = RngData.Read(context);
            data.enemyItemPatternIndex = version > 1 ? reader.ReadPackedInt32() : reader.ReadInt32();
            data.enemyInventory = InventoryData.Read(context);

            return data;
        }

        void ITypedRunData.Write(WriterContext context) => Write(context);

        internal void Write(WriterContext context)
        {
            var writer = context.Writer;

            writer.WritePacked(waveIndex);
            waveRng.Write(context);
            enemyItemRng.Write(context);
            safeWardRng.Write(context);
            writer.WritePacked(enemyItemPatternIndex);
            enemyInventory.Write(context);
        }
    }
}
