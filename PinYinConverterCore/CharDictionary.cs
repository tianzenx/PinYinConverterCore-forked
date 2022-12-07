using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Microsoft.International.Converters.PinYinConverter
{
    internal class CharDictionary
    {
        internal int Length;

        internal int Count;

        internal short Offset;

        internal readonly byte[] Reserved = new byte[24];

        private const bool UseMap = true;

        internal Dictionary<char, CharUnit> CharUnitMap;
        internal List<CharUnit> CharUnitTable;

        internal readonly short EndMark = 32767;

        internal void Serialize(BinaryWriter binaryWriter)
        {
            binaryWriter.Write(this.Length);
            binaryWriter.Write(this.Count);
            binaryWriter.Write(this.Offset);
            binaryWriter.Write(this.Reserved);
            if (UseMap)
            {
                foreach (var item in this.CharUnitMap)
                {
                    item.Value.Serialize(binaryWriter);
                }
            }
            else
            {
                for (int i = 0; i < this.Count; i++)
                {
                    this.CharUnitTable[i].Serialize(binaryWriter);
                }
            }
            binaryWriter.Write(this.EndMark);
        }

        internal static CharDictionary Deserialize(BinaryReader binaryReader)
        {
            CharDictionary charDictionary = new CharDictionary();
            binaryReader.ReadInt32();
            charDictionary.Length = binaryReader.ReadInt32();
            charDictionary.Count = binaryReader.ReadInt32();
            charDictionary.Offset = binaryReader.ReadInt16();
            binaryReader.ReadBytes(24);
            if (UseMap)
            {
                var map = charDictionary.CharUnitMap = new(charDictionary.Count);
                for (int i = 0; i < charDictionary.Count; i++)
                {
                    var unit = CharUnit.Deserialize(binaryReader);
                    map.Add(unit.Char, unit);
                }
            }
            else
            {
                charDictionary.CharUnitTable = new List<CharUnit>(charDictionary.Count);
                for (int i = 0; i < charDictionary.Count; i++)
                {
                    charDictionary.CharUnitTable.Add(CharUnit.Deserialize(binaryReader));
                }
            }

            binaryReader.ReadInt16();
            return charDictionary;
        }

        internal CharUnit GetCharUnit(int index)
        {
            if (index < 0 || index >= this.Count)
            {
                throw new ArgumentOutOfRangeException("index", AssemblyResource.INDEX_OUT_OF_RANGE);
            }

            if (UseMap) throw new NotImplementedException();

            return this.CharUnitTable[index];
        }

        internal CharUnit GetCharUnit(char ch)
        {
            if (UseMap)
            {
                if (this.CharUnitMap.TryGetValue(ch, out var value))
                {
                    return value;
                }

                return null;
            }
            else
            {
                return this.CharUnitTable.Find(x => x.Char == ch);
                CharUnitPredicate @object = new CharUnitPredicate(ch);
                return this.CharUnitTable.Find(new Predicate<CharUnit>(@object.Match));
            }
        }
    }
}