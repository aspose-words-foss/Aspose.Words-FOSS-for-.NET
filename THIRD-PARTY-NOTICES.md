# Third-Party Notices

Aspose.Words FOSS for .NET is licensed under the MIT License (see [LICENSE](LICENSE)).

It contains code, a library and data derived from the third-party components listed below. Each component remains under its own
licence, reproduced here.

## 1. Source code incorporated into this project

These files were adapted by Aspose; each says so in its header and names the original it was derived from.

### 1.1 .NET Framework reference source

- Files: the generated collections in `Aspose.Foundation/Aspose.Foundation/Collections/Auto` (lists, stacks and dictionaries) and their
  templates in `Collections/Auto/Templates`; `Collections/Generic/SortedIntegerListGeneric.cs`; parts of `Base/ArrayUtil.cs`,
  `Base/MathUtil.cs` and `Base/StringUtil.cs`
- Project: https://github.com/microsoft/referencesource
- Licence: MIT

```
The MIT License (MIT)

Copyright (c) Microsoft Corporation

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### 1.2 Mono — number formatting

- Files: `Aspose.Foundation/Aspose.Foundation/Base/NumberFormatter.cs`, adapted from Mono `mcs/class/corlib/System/NumberFormatter.cs`;
  the file carries this notice
- Project: https://github.com/mono/mono
- Licence: MIT

```
Author:
  Kazuki Oikawa (kazuki@panicode.com)
  Eyal Alaluf (eyala@mainsoft.com)

Copyright (C) 2004 Novell, Inc (http://www.novell.com)
Copyright (C) 2008 Mainsoft Co. (http://www.mainsoft.com)

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the
"Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish,
distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to
the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

### 1.3 ICU — charset detection

- Files: `Aspose.Foundation/Aspose.Foundation/Charset/Charset*.cs` (9 files), ported from ICU4J `com.ibm.icu.text.CharsetDetector`
  and its recognisers; each carries the IBM copyright notice
- Project: https://icu.unicode.org
- Licence: ICU License (ICU 1.8.1 – ICU 57)

```
COPYRIGHT AND PERMISSION NOTICE

Copyright (c) 1995-2014 International Business Machines Corporation and others

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the
"Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish,
distribute, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, provided that the above
copyright notice(s) and this permission notice appear in all copies of the Software and that both the above copyright notice(s) and this
permission notice appear in supporting documentation.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT OF THIRD PARTY RIGHTS. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR
HOLDERS INCLUDED IN THIS NOTICE BE LIABLE FOR ANY CLAIM, OR ANY SPECIAL INDIRECT OR CONSEQUENTIAL DAMAGES, OR ANY DAMAGES WHATSOEVER
RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF OR IN
CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.

Except as contained in this notice, the name of a copyright holder shall not be used in advertising or otherwise to promote the sale, use
or other dealings in this Software without prior written authorization of the copyright holder.
```

## 2. Libraries

### 2.1 Bouncy Castle C# API 1.7

- Shipped as: `BouncyCastle.Crypto.dll` (`packages/BouncyCastle.1.7.0`), merged into the single published assembly
- Project: https://www.bouncycastle.org/csharp/
- Licence: Bouncy Castle Licence (MIT), as shipped with release 1.7

```
Copyright (c) 2000-2011 The Legion Of The Bouncy Castle (http://www.bouncycastle.org)

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the
"Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish,
distribute, sub license, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to
the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

### 2.2 Aspose's own assemblies merged into the published one

Two further assemblies are merged and internalized into the single published assembly. Neither is third-party: both are Aspose's own
code, covered by this project's MIT licence like the rest of the repository. They are listed here so that the contents of the shipped
assembly are accounted for in full.

- `Aspose.JavaAttributes.dll` (`packages/Aspose.JavaAttributes`) - attributes that steer the C#-to-Java port, such as `[JavaDelete]`.
  They carry no behaviour of their own.
- `CodePorting.Translator.Cs2Cpp.Control.dll` (`packages/CodePorting.Translator.Cs2Cpp.Control`), version 22.6.0.0,
  "Copyright (c) Aspose 2013-2022. All rights reserved." - attributes that steer the C#-to-C++ translator, such as
  `[CppConstMethod]` and `[CppSkipEntity]`, and likewise without behaviour. Newer versions published under this package id on
  nuget.org come from a different company under its own licence; this build uses the Aspose assembly checked in here.

The NuGet packages the cross-platform targets reference (SkiaSharp, BitMiracle.LibTiff.NET, System.Text.Encoding.CodePages,
Microsoft.Win32.Registry) are not bundled: they are restored by the package manager under their own licences, see the README.

## 3. Resources

### 3.1 Fanwood font

- File: `Aspose.Foundation/Aspose.Foundation/Resources/Fanwood.ttf` (version 1.1), embedded into the assembly as the last-resort font
- Licence: MIT, as recorded in the font's own name table

```
Copyright (c) 2011, Barry Schwartz

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the
"Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish,
distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to
the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

### 3.2 Unicode Character Database

- Files: `Aspose.Words.Tests/Generators/Unicode/UnicodeData.txt` and `BidiMirroring.txt` (Unicode 5.1), the tables generated from them
  in `Aspose.Foundation/Aspose.Foundation/Bidi/UnicodeCharacterTables.cs`, and the conformance test data
  `Aspose.Foundation/TestData/Bidi/BidiTest.txt` (Unicode 5.2)
- Project: https://www.unicode.org/ucd/
- Licence: Unicode License v3

```
UNICODE LICENSE V3

COPYRIGHT AND PERMISSION NOTICE

Copyright © 1991-2026 Unicode, Inc.

NOTICE TO USER: Carefully read the following legal agreement. BY
DOWNLOADING, INSTALLING, COPYING OR OTHERWISE USING DATA FILES, AND/OR
SOFTWARE, YOU UNEQUIVOCALLY ACCEPT, AND AGREE TO BE BOUND BY, ALL OF THE
TERMS AND CONDITIONS OF THIS AGREEMENT. IF YOU DO NOT AGREE, DO NOT
DOWNLOAD, INSTALL, COPY, DISTRIBUTE OR USE THE DATA FILES OR SOFTWARE.

Permission is hereby granted, free of charge, to any person obtaining a
copy of data files and any associated documentation (the "Data Files") or
software and any associated documentation (the "Software") to deal in the
Data Files or Software without restriction, including without limitation
the rights to use, copy, modify, merge, publish, distribute, and/or sell
copies of the Data Files or Software, and to permit persons to whom the
Data Files or Software are furnished to do so, provided that either (a)
this copyright and permission notice appear with all copies of the Data
Files or Software, or (b) this copyright and permission notice appear in
associated Documentation.

THE DATA FILES AND SOFTWARE ARE PROVIDED "AS IS", WITHOUT WARRANTY OF ANY
KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT OF
THIRD PARTY RIGHTS.

IN NO EVENT SHALL THE COPYRIGHT HOLDER OR HOLDERS INCLUDED IN THIS NOTICE
BE LIABLE FOR ANY CLAIM, OR ANY SPECIAL INDIRECT OR CONSEQUENTIAL DAMAGES,
OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS,
WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION,
ARISING OUT OF OR IN CONNECTION WITH THE USE OR PERFORMANCE OF THE DATA
FILES OR SOFTWARE.

Except as contained in this notice, the name of a copyright holder shall
not be used in advertising or otherwise to promote the sale, use or other
dealings in these Data Files or Software without prior written
authorization of the copyright holder.
```
