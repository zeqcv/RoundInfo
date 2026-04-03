# RoundInfo

RoundInfo, Counter-Strike 2 için yazdığım, CounterStrikeSharp tabanlı hafif bir eklentidir.  
Her round başlangıcında oyuncuların sohbet ekranına temiz ve özelleştirilebilir bir round bilgisini yazar.

---

## 🇬🇧 English

### Overview

I developed RoundInfo for game server owners who want a simple and easy-to-maintain round information system.

Instead of hardcoding everything, the plugin is driven by:

- `lang/*.json` → multilingual chat templates  
- `maps.json` → friendly map names  
- built-in placeholders → server, round, map, player count, score  

---

### Features

- Prints a single clean chat line at the start of each round  
- Language support via JSON files (`en.json`, `tr.json`, etc.)  
- Supports CounterStrikeSharp color tags inside messages  
- Converts raw map names (`de_dust2`) into friendly names (`Dust 2`)  
- Automatic fallback if language or map entry is missing  
- Lightweight and easy to customize for public servers  

---

### Requirements

- Metamod:Source  
- CounterStrikeSharp  
- .NET 8 compatible environment  

---

### Installation

1. Download latest release from GitHub  
2. Extract the archive  
3. Copy plugin folder:

```text
game/csgo/addons/counterstrikesharp/plugins/RoundInfo
```

4. Make sure required files exist:

```text
RoundInfo.dll
maps.json
lang/en.json
lang/tr.json
```

5. Restart server or change map  

---

### Folder Structure

```text
addons/
  counterstrikesharp/
    plugins/
      RoundInfo/
        RoundInfo.dll
        RoundInfo.pdb
        RoundInfo.deps.json
        maps.json
        lang/
          en.json
          tr.json
```

---

### Language System

Language files are located in `lang/` and loaded based on player language.

Example:

```json
{
  "roundInfo": "{lime}{Server.CurrentRound}. Round {default}| Map: {red}{Server.BeautifiedMapName} {default}| Players: {yellow}{Server.Players}{default}/{yellow}{Server.MaxPlayers}"
}
```

Fallback: `en.json`

---

### Map System

Defined in `maps.json`:

```json
{
  "de_dust2": "Dust 2",
  "de_mirage": "Mirage"
}
```

If missing → auto fallback name

---

### Placeholders

Available inside `lang/*.json`:

- {Server.CurrentRound}
- {Server.MaxRounds}
- {Server.MapName}
- {Server.BeautifiedMapName}
- {Server.Players}
- {Server.MaxPlayers}
- {Server.Hostname}
- {Server.IP}
- {Server.Port}
- {Server.Address}
- {Server.TScore}
- {Server.CTScore}
- {Player.Name}

---

### Colors

Uses CounterStrikeSharp chat color tags:

```
{default} {lime} {red} {yellow} {orange} {lightpurple}
```

---

### Build

```bash
dotnet restore
dotnet build -c Release
```

---

### Customization

- Edit `lang/*.json` → change messages  
- Edit `maps.json` → change map names  
- Keep configs simple and readable  

---

### Troubleshooting

**Map names not working?**

- Check `maps.json` location  
- Validate JSON  
- Verify exact key (`de_dust2`)  

**Language not working?**

- Check `lang/` folder  
- File names must match language codes  
- Ensure `RoundInfo` exists  

---

### Contact

- Open issue 
- Support: https://buymeacoffee.com/zeqcv  

---

## 🇹🇷 Türkçe

### Genel Bakış

RoundInfo, Counter-Strike 2 için yazdığım hafif ve sade bir round bilgi eklentisidir.  
Tamamen chat üzerinden çalışır ve kolayca özelleştirilebilir.

---

### Özellikler

- Her round başında tek satır bilgi mesajı  
- JSON tabanlı çoklu dil desteği  
- Renk etiketleri desteği  
- Map isimlerini otomatik düzenleme  
- Eksik veri durumunda fallback sistemi  
- Küçük, temiz ve performans dostu  

---

### Kurulum

1. GitHub’dan indir  
2. Arşivi çıkar  
3. Klasörü buraya at:

```text
game/csgo/addons/counterstrikesharp/plugins/RoundInfo
```

4. Dosyaları kontrol et:

```text
RoundInfo.dll
maps.json
lang/en.json
lang/tr.json
```

5. Server restart / map change  

---

### Özelleştirme

- Mesajlar → `lang/*.json`  
- Map isimleri → `maps.json`  

---

### Sorun Giderme

**Map görünmüyor:**

- maps.json doğru yerde mi  
- key doğru mu  

**Dil çalışmıyor:**

- lang klasörü var mı  
- dosya adı doğru mu  

---

## License

See [LICENSE](./LICENSE)
