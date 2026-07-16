using System.Collections.Generic;
using System.IO;

namespace SimpleTransistors
{
    public static class TransistorLinkStorage
    {
        private const string FileName = "transistor_links.dat";
        private static readonly Vector3i EmptySlot = new Vector3i(0, -9999, 0);

        public static void Save()
        {
            List<TransistorBase> transistorsWithConditions = new List<TransistorBase>();
            foreach (PowerTrigger trigger in PowerManager.Instance.PowerTriggers)
            {
                TransistorBase transistor = trigger as TransistorBase;
                if (transistor != null && transistor.HasConditionalSources)
                {
                    transistorsWithConditions.Add(transistor);
                }
            }

            string path = string.Format("{0}/{1}", GameIO.GetSaveGameDir(), FileName);
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(transistorsWithConditions.Count);
                foreach (TransistorBase transistor in transistorsWithConditions)
                {
                    StreamUtils.Write(bw, transistor.Position);
                    StreamUtils.Write(bw, (transistor.ConditionalSourceA != null) ? transistor.ConditionalSourceA.Position : EmptySlot);
                    StreamUtils.Write(bw, (transistor.ConditionalSourceB != null) ? transistor.ConditionalSourceB.Position : EmptySlot);
                }
            }
        }

        public static void Load()
        {
            string path = string.Format("{0}/{1}", GameIO.GetSaveGameDir(), FileName);
            if (!File.Exists(path))
            {
                return;
            }

            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs))
            {
                int count = br.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    Vector3i transistorPos = StreamUtils.ReadVector3i(br);
                    Vector3i slotA = StreamUtils.ReadVector3i(br);
                    Vector3i slotB = StreamUtils.ReadVector3i(br);

                    PowerItem item = PowerManager.Instance.GetPowerItemByWorldPos(transistorPos);
                    TransistorBase transistor = item as TransistorBase;
                    if (transistor == null)
                    {
                        continue;
                    }

                    if (slotA.y != -9999)
                    {
                        PowerItem source = PowerManager.Instance.GetPowerItemByWorldPos(slotA);
                        if (source != null) transistor.AddConditionalSource(source);
                    }
                    if (slotB.y != -9999)
                    {
                        PowerItem source = PowerManager.Instance.GetPowerItemByWorldPos(slotB);
                        if (source != null) transistor.AddConditionalSource(source);
                    }
                }
            }
        }
    }
}