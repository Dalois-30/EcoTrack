# 🏗️ Instructions de Build - EcoTrack

## Commandes de Build Rapides

### Build Debug (Développement)

```bash
# Android
dotnet build -f net8.0-android

# iOS (macOS uniquement)
dotnet build -f net8.0-ios

# Les deux plateformes
dotnet build
```

### Build Release (Production)

```bash
# Android Release
dotnet build -f net8.0-android -c Release

# iOS Release
dotnet build -f net8.0-ios -c Release

# Avec optimisation
dotnet build -c Release /p:AndroidEnableProfiledAot=true
```

### Run (Build + Deploy + Launch)

```bash
# Android
dotnet build -t:Run -f net8.0-android

# iOS Simulator
dotnet build -t:Run -f net8.0-ios

# Avec spécification de l'appareil
dotnet build -t:Run -f net8.0-android -p:AndroidDevice=emulator-5554
```

### Clean (Nettoyage)

```bash
# Nettoyer les builds précédents
dotnet clean

# Nettoyer et rebuild
dotnet clean && dotnet build
```

### Restore (Restauration des packages)

```bash
# Restaurer les packages NuGet
dotnet restore

# Forcer la restauration
dotnet restore --force
```

## 📦 Publication

### Android APK

```bash
# Créer un APK
dotnet publish -f net8.0-android -c Release

# APK signé (nécessite keystore)
dotnet publish -f net8.0-android -c Release \
  /p:AndroidKeyStore=true \
  /p:AndroidSigningKeyStore=myapp.keystore \
  /p:AndroidSigningKeyAlias=myapp \
  /p:AndroidSigningKeyPass=password \
  /p:AndroidSigningStorePass=password
```

**Emplacement de l'APK:**
```
bin/Release/net8.0-android/publish/com.ecotrack.app-Signed.apk
```

### Android AAB (Google Play)

```bash
# Créer un Android App Bundle
dotnet publish -f net8.0-android -c Release \
  /p:AndroidPackageFormat=aab

# AAB signé
dotnet publish -f net8.0-android -c Release \
  /p:AndroidPackageFormat=aab \
  /p:AndroidKeyStore=true \
  /p:AndroidSigningKeyStore=myapp.keystore \
  /p:AndroidSigningKeyAlias=myapp \
  /p:AndroidSigningKeyPass=password \
  /p:AndroidSigningStorePass=password
```

**Emplacement de l'AAB:**
```
bin/Release/net8.0-android/publish/com.ecotrack.app-Signed.aab
```

### iOS IPA

```bash
# Créer une archive iOS
dotnet publish -f net8.0-ios -c Release

# Pour distribution App Store
dotnet publish -f net8.0-ios -c Release \
  /p:ArchiveOnBuild=true \
  /p:RuntimeIdentifier=ios-arm64 \
  /p:CodesignKey="iPhone Distribution" \
  /p:CodesignProvision="EcoTrack Distribution"
```

**Emplacement de l'IPA:**
```
bin/Release/net8.0-ios/ios-arm64/publish/EcoTrack.ipa
```

## 🔐 Signature Android

### Créer un Keystore

```bash
# Générer un nouveau keystore
keytool -genkey -v -keystore ecotrack.keystore \
  -alias ecotrack \
  -keyalg RSA \
  -keysize 2048 \
  -validity 10000

# Vérifier le keystore
keytool -list -v -keystore ecotrack.keystore
```

### Configurer la Signature

Créer un fichier `signing.props`:

```xml
<Project>
  <PropertyGroup>
    <AndroidKeyStore>true</AndroidKeyStore>
    <AndroidSigningKeyStore>ecotrack.keystore</AndroidSigningKeyStore>
    <AndroidSigningKeyAlias>ecotrack</AndroidSigningKeyAlias>
    <AndroidSigningKeyPass>VotreMotDePasse</AndroidSigningKeyPass>
    <AndroidSigningStorePass>VotreMotDePasse</AndroidSigningStorePass>
  </PropertyGroup>
</Project>
```

Puis importer dans `EcoTrack.csproj`:

```xml
<Import Project="signing.props" Condition="Exists('signing.props')" />
```

## 🎯 Configurations de Build

### Debug Configuration

```xml
<PropertyGroup Condition="'$(Configuration)' == 'Debug'">
  <AndroidEnableProfiledAot>false</AndroidEnableProfiledAot>
  <AndroidUseAapt2>true</AndroidUseAapt2>
  <EmbedAssembliesIntoApk>false</EmbedAssembliesIntoApk>
</PropertyGroup>
```

### Release Configuration

```xml
<PropertyGroup Condition="'$(Configuration)' == 'Release'">
  <AndroidEnableProfiledAot>true</AndroidEnableProfiledAot>
  <AndroidUseAapt2>true</AndroidUseAapt2>
  <RunAOTCompilation>true</RunAOTCompilation>
  <PublishTrimmed>true</PublishTrimmed>
  <EmbedAssembliesIntoApk>true</EmbedAssembliesIntoApk>
</PropertyGroup>
```

## 🚀 Optimisations

### Activation du Trimming

```bash
# Build avec trimming pour réduire la taille
dotnet publish -c Release /p:PublishTrimmed=true
```

### Activation de l'AOT (Ahead-of-Time Compilation)

```bash
# Android avec AOT
dotnet publish -f net8.0-android -c Release \
  /p:AndroidEnableProfiledAot=true \
  /p:RunAOTCompilation=true
```

### Compression des Assemblies

```bash
# Build avec compression
dotnet publish -c Release \
  /p:AndroidEnableAssemblyCompression=true
```

## 📊 Tailles de Build

| Configuration | Android APK | iOS IPA | Remarques |
|---------------|-------------|---------|-----------|
| Debug | ~80 MB | ~100 MB | Non optimisé |
| Release | ~50 MB | ~70 MB | Optimisé |
| Release + Trimming | ~35 MB | ~50 MB | Très optimisé |
| Release + AOT | ~40 MB | ~55 MB | Performance maximale |

## 🐛 Troubleshooting Build

### Erreur: "SDK not found"

```bash
# Vérifier les SDK installés
dotnet --list-sdks

# Réinstaller le workload
dotnet workload install maui --force
```

### Erreur: "Android SDK not found"

```bash
# Définir ANDROID_HOME
export ANDROID_HOME=$HOME/Android/Sdk

# Vérifier
echo $ANDROID_HOME
```

### Erreur: "Out of memory"

```bash
# Augmenter la mémoire Java pour Gradle (Android)
export JAVA_OPTS="-Xmx4096m"

# Ou créer gradle.properties
echo "org.gradle.jvmargs=-Xmx4096m" > gradle.properties
```

### Erreur de restauration NuGet

```bash
# Nettoyer le cache NuGet
dotnet nuget locals all --clear

# Restaurer
dotnet restore --force
```

### Build lent

```bash
# Utiliser le cache incremental
dotnet build --no-incremental false

# Paralléliser le build
dotnet build -m
```

## 📱 Tests de Build

### Build Matrix (CI/CD)

```yaml
# Exemple GitHub Actions
strategy:
  matrix:
    os: [windows-latest, macos-latest]
    configuration: [Debug, Release]
    framework: [net8.0-android, net8.0-ios]
```

### Vérifications Pre-Build

```bash
# Vérifier la syntaxe C#
dotnet format --verify-no-changes

# Vérifier les warnings
dotnet build /warnaserror

# Analyser le code
dotnet build /p:CodeAnalysisRuleSet=rules.ruleset
```

## 🔄 Scripts de Build Automatisés

### build.sh (Linux/macOS)

```bash
#!/bin/bash
set -e

echo "🧹 Nettoyage..."
dotnet clean

echo "📦 Restauration des packages..."
dotnet restore

echo "🔨 Build Android Debug..."
dotnet build -f net8.0-android

echo "🔨 Build Android Release..."
dotnet build -f net8.0-android -c Release

echo "✅ Build terminé avec succès!"
```

### build.ps1 (Windows PowerShell)

```powershell
Write-Host "🧹 Nettoyage..." -ForegroundColor Yellow
dotnet clean

Write-Host "📦 Restauration des packages..." -ForegroundColor Yellow
dotnet restore

Write-Host "🔨 Build Android Debug..." -ForegroundColor Yellow
dotnet build -f net8.0-android

Write-Host "🔨 Build Android Release..." -ForegroundColor Yellow
dotnet build -f net8.0-android -c Release

Write-Host "✅ Build terminé avec succès!" -ForegroundColor Green
```

### Rendre exécutable

```bash
chmod +x build.sh
./build.sh
```

## 📈 Métriques de Build

### Mesurer le temps de build

```bash
# Linux/macOS
time dotnet build

# Windows PowerShell
Measure-Command { dotnet build }
```

### Analyser la taille

```bash
# Taille de l'APK
du -h bin/Release/net8.0-android/publish/*.apk

# Contenu de l'APK
unzip -l bin/Release/net8.0-android/publish/*.apk
```

## 🎓 Bonnes Pratiques

1. **Toujours nettoyer avant une release**: `dotnet clean`
2. **Tester en Release avant publication**: Les bugs peuvent être différents
3. **Versionner le keystore**: Mais ne jamais le commit dans Git
4. **Utiliser des variables d'environnement**: Pour les secrets
5. **Automatiser les builds**: CI/CD avec GitHub Actions ou Azure DevOps
6. **Tester sur vrais appareils**: Les émulateurs ne suffisent pas
7. **Monitorer la taille de l'APK**: Éviter qu'elle n'explose
8. **Documenter les configurations**: Pour l'équipe

## 🚢 Checklist Pre-Release

- [ ] Version incrémentée dans `.csproj`
- [ ] Tests unitaires passent
- [ ] Build Release sans warnings
- [ ] APK signé correctement
- [ ] Testé sur appareils réels
- [ ] Permissions Android vérifiées
- [ ] Icônes et splash screen OK
- [ ] Changelog mis à jour
- [ ] Documentation à jour
- [ ] Backup du keystore sécurisé

Bon build ! 🚀
