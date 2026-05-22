#!/bin/bash
# Script de test rapide du Payload Protector

echo "=== Test Payload Protector ==="

# Créer un fichier factice
python3 -c "import os; open('test.exe', 'wb').write(os.urandom(5120))"

# Test 1: Mode basique
echo "Test 1: Mode basique fileless..."
python3 payload_protector.py test.exe -o test1.cs -v

# Test 2: Mode standard avec stealth
echo "Test 2: Mode standard + stealth..."
python3 payload_protector.py test.exe -o test2.cs --mode standard --stealth -v

# Test 3: Loader Python
echo "Test 3: Loader Python..."
python3 payload_protector.py test.exe -o test3.py --lang python --stealth -v

# Test 4: Compression LZMA + Chacha20
echo "Test 4: LZMA + ChaCha20..."
python3 payload_protector.py test.exe -o test4.cs --compression lzma --encryption chacha20 -v

# Nettoyage
rm -f test.exe

echo "=== Tests terminés ==="
