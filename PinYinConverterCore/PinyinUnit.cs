using System;
using System.IO;
using System.Text;

namespace Microsoft.International.Converters.PinYinConverter
{
    public class PinyinUnit
    {
        static readonly char[] TrimChars = new char[1];

        public readonly string Pinyin;
        public readonly string PinyinNonTone;
        public readonly string PinyinNonToneLower;

        public readonly char PinyinAcronymChar;
        public readonly char PinyinAcronymCharLower;
        public readonly string PinyinAcronymString;
        public readonly string PinyinAcronymStringLower;

        public PinyinUnit(string pinyin1)
        {
            var pinyin = string.Intern(pinyin1.TrimEnd(TrimChars));
            var pinyinNonTone = string.Intern(pinyin.Substring(0, pinyin.Length - 1));
            var acronymChar = pinyin[0];
            var acronymCharLower = Char.ToLowerInvariant(acronymChar);
            Pinyin = pinyin;
            PinyinNonTone = pinyinNonTone;
            PinyinNonToneLower = string.Intern(pinyinNonTone.ToLowerInvariant());
            PinyinAcronymChar = acronymChar;
            PinyinAcronymCharLower = acronymCharLower;
            PinyinAcronymString = string.Intern(acronymChar.ToString());
            PinyinAcronymStringLower = string.Intern(acronymCharLower.ToString());
        }

        internal static PinyinUnit Deserialize(BinaryReader binaryReader)
        {
            byte[] bytes = binaryReader.ReadBytes(7);
            var pinyin = Encoding.ASCII.GetString(bytes, 0, 7);
            PinyinUnit pinyinUnit = new PinyinUnit(pinyin);

            return pinyinUnit;
        }

        internal void Serialize(BinaryWriter binaryWriter)
        {
            byte[] array = new byte[7];
            Encoding.ASCII.GetBytes(this.Pinyin, 0, this.Pinyin.Length, array, 0);
            binaryWriter.Write(array);
        }
    }
}