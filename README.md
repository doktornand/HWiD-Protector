# Payload Protector - CodeCartographer v2.0

Système de protection d'exécutable C# avec compression, chiffrement, anti-reverse et exécution fileless.

## Fonctionnalités

### Compression
- **Algorithmes**: zlib, bz2, lzma
- **Niveaux**: 1-9
- **Passes multiples**: 1-3 couches de compression

### Chiffrement
- **AES-256-GCM**: Chiffrement authentifié avec nonce aléatoire
- **ChaCha20-Poly1305**: Alternative moderne à AES
- **XOR étendu**: Fallback si cryptography non installé
- **Dérivation de clé**: PBKDF2 (500000+ itérations) ou Scrypt

### Anti-Reverse
- **Anti-Debugging**: IsDebuggerPresent, CheckRemoteDebuggerPresent, NtGlobalFlag
- **Anti-VM**: Détection BIOS, processus VM, MAC address
- **Anti-Sandbox**: Vérification CPU, RAM, processus, disque
- **Timing Checks**: Détection d'anomalies de timing

### Furtivité
- **String Obfuscation**: XOR rotatif + base64
- **Process Spoofing**: Noms de processus légitimes (svchost, explorer)
- **Fichiers cachés**: Attributs HIDDEN et SYSTEM
- **Opérations leurres**: Code mort et calculs inutiles

### Modes d'Exécution
- **Standard**: Écriture fichier temporaire + exécution
- **Fileless**: Chargement en mémoire via réflexion .NET / PowerShell
- **Auto-suppression**: Nettoyage post-exécution

### Intégrité
- **HMAC-SHA256**: Vérification du payload
- **Date d'expiration**: Validité temporelle configurable

## Installation

```bash
pip install cryptography psutil wmi
```

## Utilisation

### Basique (mode fileless, compression + chiffrement)
```bash
python payload_protector.py verify.exe -o protected.cs
```

### Mode standard avec furtivité maximale
```bash
python payload_protector.py verify.exe -o protected.cs \
    --mode standard \
    --stealth \
    --compression lzma \
    --compression-layers 3 \
    --encryption chacha20 \
    --pbkdf2-iterations 1000000 \
    --delay 5 \
    --expiration 2026-12-31
```

### Génération d'un loader Python autonome
```bash
python payload_protector.py verify.exe -o loader.py --lang python \
    --fileless \
    --anti-debug --anti-vm --anti-sandbox \
    --integrity-check
```

### Options disponibles

| Option | Description | Défaut |
|--------|-------------|--------|
| `--compression` | Algorithme: none, zlib, bz2, lzma | zlib |
| `--compression-level` | Niveau 1-9 | 9 |
| `--compression-layers` | Passes 1-3 | 2 |
| `--encryption` | Algorithme: none, aes, chacha20, xor | aes |
| `--kdf` | Dérivation: pbkdf2, scrypt | pbkdf2 |
| `--pbkdf2-iterations` | Itérations PBKDF2 | 500000 |
| `--mode` | Exécution: standard, fileless | fileless |
| `--stealth` | Active toutes les protections | False |
| `--anti-debug` | Détecte les débogueurs | False |
| `--anti-vm` | Détecte les VMs | False |
| `--anti-sandbox` | Détecte les sandboxes | False |
| `--integrity-check` | Vérifie l'intégrité | False |
| `--expiration` | Date YYYY-MM-DD | None |
| `--delay` | Délai secondes | 0 |
| `--self-delete` | Auto-suppression | False |
| `--process-spoofing` | Usurpe le nom | False |
| `--verbose` | Mode verbeux | False |

## Architecture

```
verify.exe
    ↓
[Compression multi-passes] → zlib/bz2/lzma
    ↓
[Chiffrement] → AES-256-GCM / ChaCha20-Poly1305
    ↓
[Intégrité] → HMAC-SHA256
    ↓
[Encodage] → Base64
    ↓
Loader C# / Python (embedded payload)
    ↓
[Déchiffrement → Décompression → Exécution]
```

## Fichiers générés

- `protected.cs`: Loader C# autonome (compiler avec `csc protected.cs`)
- `loader.py`: Loader Python autonome (exécuter avec `python loader.py`)
- `.meta.json`: Métadonnées de protection (mot de passe, sel, config)

## Sécurité

> **Avertissement**: Aucune protection n'est inviolable. Ce système vise à:
> - Augmenter le coût d'analyse (temps + expertise)
> - Décourager les attaquants opportunistes
> - Protéger contre l'ingénierie inverse basique
> - Ne pas remplacer une architecture de sécurité solide

## Compilation du loader C#

```bash
# Avec .NET Framework
csc protected.cs /r:System.Management.dll /r:Microsoft.VisualBasic.dll

# Avec .NET Core
dotnet build protected.cs
```

## Dépendances

- Python 3.8+
- `cryptography` (optionnel, fallback XOR disponible)
- `psutil` (pour anti-VM/anti-sandbox avancé)
- `wmi` (pour anti-VM sur Windows)

## Licence

Usage éducatif et protection légitime de logiciels propriétaires uniquement.
