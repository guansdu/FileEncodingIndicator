using System;
using System.IO;
using System.Text;
using EditorConfig.Core;

namespace FileEncodingIndicator
{
    internal static class SavedFileEncoding
    {
        private enum ByteKind
        {
            Invalid,
            Ascii,
            Utf8,
            Utf8WithBom
        }

        private static readonly Encoding StrictUtf8 = new UTF8Encoding(
            encoderShouldEmitUTF8Identifier: false,
            throwOnInvalidBytes: true);

        public static (string Name, string Explanation)? GetLabel(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !Path.IsPathRooted(filePath))
            {
                return null;
            }

            try
            {
                var config = new EditorConfigParser().Parse(filePath);
                config.Properties.TryGetValue("charset", out string charset);

                ByteKind kind;
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete))
                {
                    kind = ReadByteKind(stream);
                }

                return GetLabel(kind, charset);
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            catch (DecoderFallbackException)
            {
                return null;
            }
        }

        private static (string Name, string Explanation)? GetLabel(ByteKind kind, string charset)
        {
            if (kind == ByteKind.Invalid)
            {
                return null;
            }

            if (kind == ByteKind.Utf8WithBom)
            {
                return ("UTF-8 with BOM", "The saved file begins with a UTF-8 byte-order mark.");
            }

            if (charset == "utf-8" || charset == "utf-8-bom")
            {
                return ("UTF-8", "UTF-8 per .editorconfig, verified against the saved bytes.");
            }

            if (!string.IsNullOrEmpty(charset) && charset != "unset")
            {
                return null;
            }

            if (kind == ByteKind.Ascii)
            {
                return ("UTF-8", "UTF-8 assumed. The saved bytes contain only ASCII and are compatible with several encodings.");
            }

            return ("UTF-8 (inferred)", "The saved bytes form valid UTF-8 sequences without a byte-order mark.");
        }

        private static ByteKind ReadByteKind(Stream stream)
        {
            Decoder decoder = StrictUtf8.GetDecoder();
            var bytes = new byte[4096];
            var characters = new char[StrictUtf8.GetMaxCharCount(bytes.Length)];
            bool readFirstCharacter = false;
            bool hasBom = false;
            bool hasNonAscii = false;

            while (true)
            {
                int count = stream.Read(bytes, 0, bytes.Length);
                // Flush at EOF so the decoder rejects an incomplete final UTF-8 sequence.
                int decoded = decoder.GetChars(bytes, 0, count, characters, 0, flush: count == 0);
                if (count == 0)
                {
                    if (hasBom)
                    {
                        return ByteKind.Utf8WithBom;
                    }

                    return hasNonAscii ? ByteKind.Utf8 : ByteKind.Ascii;
                }

                if (!readFirstCharacter && decoded > 0)
                {
                    hasBom = characters[0] == '\uFEFF';
                    readFirstCharacter = true;
                }

                for (int i = 0; i < count; i++)
                {
                    if (bytes[i] == 0)
                    {
                        return ByteKind.Invalid;
                    }

                    hasNonAscii |= bytes[i] >= 128;
                }
            }
        }
    }
}
