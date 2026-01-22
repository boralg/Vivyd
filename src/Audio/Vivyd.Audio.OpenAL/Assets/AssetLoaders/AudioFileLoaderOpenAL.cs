using Silk.NET.OpenAL;
using System.Buffers.Binary;
using Vivyd.Assets.AssetLoaders;

namespace Vivyd.Audio.Silk.Assets.AssetLoaders;

public class AudioFileLoaderOpenAL : AssetFileLoader<IAudio>
{
    protected AudioContextOpenAL Context { get; }

    public AudioFileLoaderOpenAL(AudioContextOpenAL context)
    {
        Context = context;
    }

    /// <summary>
    /// Loads an IAudio object from the specified file path.
    /// </summary>
    /// <param name="path">The path to the audio file to load.</param>
    /// <returns>An IAudio object loaded from the specified file.</returns>
    /// <exception cref="ArgumentException">Thrown when the file is not in RIFF or WAVE format, or if an unsupported format is encountered.</exception>
    public override unsafe IAudio Load(string path)
    {
        ReadOnlySpan<byte> file = File.ReadAllBytes(path);
        int index = 0;
        if (file[index++] != 'R' || file[index++] != 'I' || file[index++] != 'F' || file[index++] != 'F')
        {
            throw new ArgumentException("Given file is not in RIFF format");
        }

        index += 4;
        if (file[index++] != 'W' || file[index++] != 'A' || file[index++] != 'V' || file[index++] != 'E')
        {
            throw new ArgumentException("Given file is not in WAVE format");
        }

        int sampleRate = -1;
        BufferFormat format = 0;

        var buffer = Context.Al.GenBuffer();

        while (index + 4 < file.Length)
        {
            var identifier = "" + (char)file[index++] + (char)file[index++] + (char)file[index++] + (char)file[index++];
            var size = BinaryPrimitives.ReadInt32LittleEndian(file.Slice(index, 4));
            
            index += 4;

            switch (identifier)
            {
                case "fmt " when size != 16:
                    throw new ArgumentException($"Unknown audio format detected with subchunk1 size {size}.");
                case "fmt ":
                {
                    var audioFormat = BinaryPrimitives.ReadInt16LittleEndian(file.Slice(index, 2));
                    index += 2;

                    if (audioFormat != 1)
                    {
                        Console.WriteLine($"Unknown audio format detected with ID {audioFormat}");
                    }
                    else
                    {
                        var numChannels = BinaryPrimitives.ReadInt16LittleEndian(file.Slice(index, 2));

                        index += 2;
                        sampleRate = BinaryPrimitives.ReadInt32LittleEndian(file.Slice(index, 4));
                        index += 4;
                        //byteRate = BinaryPrimitives.ReadInt32LittleEndian(file.Slice(index, 4));
                        index += 4;
                        //blockAlign = BinaryPrimitives.ReadInt16LittleEndian(file.Slice(index, 2));
                        index += 2;
                        var bitsPerSample = BinaryPrimitives.ReadInt16LittleEndian(file.Slice(index, 2));
                        index += 2;

                        switch (numChannels)
                        {
                            case 1 when bitsPerSample == 8:
                                format = BufferFormat.Mono8;
                                break;
                            case 1 when bitsPerSample == 16:
                                format = BufferFormat.Mono16;
                                break;
                            case 1:
                                throw new ArgumentException($"Unable to load audio with buffer format mono {bitsPerSample}.");
                            case 2 when bitsPerSample == 8:
                                format = BufferFormat.Stereo8;
                                break;
                            case 2 when bitsPerSample == 16:
                                format = BufferFormat.Stereo16;
                                break;
                            case 2:
                                throw new ArgumentException($"Unable to load audio with buffer format stereo {bitsPerSample}.");
                            default:
                                throw new ArgumentException($"Unable to load audio with {numChannels} channels.");
                        }
                    }

                    break;
                }
                case "data":
                {
                    var data = file.Slice(44, size);
                    index += size;

                    fixed (byte* pData = data)
                        Context.Al.BufferData(buffer, format, pData, size, sampleRate);

                    break;
                }
                default /*case "JUNK" or "iXML"*/:
                    index += size;
                    break;
            }
        }

        return new AudioOpenAL(Context, buffer);
    }
}