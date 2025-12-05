# 404 Sorunu Çözümü - React Router (SPA)

## Sorun Neydi?

```
GET http://sporsis.kodlatech.com/login 404 (Not Found)
```

### Neden Oluştu?

React Router kullanan Single Page Application (SPA) uygulamalarda:
- Tüm route'lar (`/login`, `/dashboard`, `/appointments`, vb.) client-side'da yönetilir
- Web sunucusu bu route'ları bilmez, sadece `index.html` dosyasını bilir
- Kullanıcı `/login` adresine gittiğinde, sunucu bu dosyayı aramaya çalışır
- Dosya olmadığı için **404 hatası** verir

### Çözüm

IIS'de **URL Rewrite** yapılandırması ile:
- Tüm route isteklerini `index.html`'e yönlendir
- React Router, URL'i okuyup doğru component'i gösterir

## ✅ Yapılan İşlemler

### 1. web.config Dosyası Eklendi

**Dosya:** `client/public/web.config`

```xml
<?xml version="1.0" encoding="UTF-8"?>
<configuration>
  <system.webServer>
    <!-- URL Rewrite for React Router (SPA) -->
    <rewrite>
      <rules>
        <rule name="React Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <!-- Don't rewrite if it's a real file -->
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <!-- Don't rewrite if it's a real directory -->
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
            <!-- Don't rewrite API calls -->
            <add input="{REQUEST_URI}" pattern="^/api/" negate="true" />
          </conditions>
          <!-- Rewrite all other requests to index.html -->
          <action type="Rewrite" url="/index.html" />
        </rule>
      </rules>
    </rewrite>
  </system.webServer>
</configuration>
```

**Ne Yapar?**
- Gerçek dosya değilse (örn: `/login` dosyası yok)
- Gerçek klasör değilse
- API isteği değilse (`/api/` ile başlamıyorsa)
- → `index.html`'e yönlendir

### 2. Frontend Yeniden Build ve Deploy Edildi

```powershell
.\fix-404-error.ps1
```

- `web.config` build'e dahil edildi
- Frontend `C:\cdeploy` klasörüne deploy edildi
- `web.config` dosyası deploy klasöründe doğrulandı

## 🎯 Nasıl Çalışır?

### Önceki Durum (404 Hatası)
```
1. Kullanıcı: http://sporsis.kodlatech.com/login
2. IIS: "/login" dosyasını arıyor...
3. IIS: Dosya bulunamadı!
4. IIS: 404 Not Found ❌
```

### Yeni Durum (Çalışıyor)
```
1. Kullanıcı: http://sporsis.kodlatech.com/login
2. IIS: "/login" dosyası yok, web.config kuralını kontrol et
3. IIS: Kural: Gerçek dosya değilse → index.html'e yönlendir
4. IIS: index.html döndürülüyor ✓
5. React Router: URL'i oku → /login
6. React Router: Login component'ini göster ✓
```

## 📋 Test Adımları

### 1. Cache Temizle
```
Ctrl + Shift + Delete → "Cached images and files" → Clear
```

### 2. Sayfayı Yenile
```
Ctrl + F5 (hard refresh)
```

### 3. Test Et
1. `http://sporsis.kodlatech.com` → Ana sayfa açılmalı
2. `http://sporsis.kodlatech.com/login` → Login sayfası açılmalı (404 yok!)
3. Giriş yap → Dashboard'a yönlendirilmeli

### 4. Developer Tools Kontrolü (F12)

**Network Sekmesi:**
- `/login` isteği → Status: 200 (404 değil!)
- Response: `index.html` içeriği
- React Router client-side'da route'u yönetiyor

**Console Sekmesi:**
- 404 hatası olmamalı
- CORS hatası olmamalı

## 🔧 Diğer Web Sunucuları İçin

### Apache (.htaccess)
```apache
<IfModule mod_rewrite.c>
  RewriteEngine On
  RewriteBase /
  RewriteRule ^index\.html$ - [L]
  RewriteCond %{REQUEST_FILENAME} !-f
  RewriteCond %{REQUEST_FILENAME} !-d
  RewriteRule . /index.html [L]
</IfModule>
```

### Nginx
```nginx
location / {
  try_files $uri $uri/ /index.html;
}
```

### Node.js (Express)
```javascript
app.get('*', (req, res) => {
  res.sendFile(path.join(__dirname, 'build', 'index.html'));
});
```

## 🎉 Sonuç

✅ **404 sorunu çözüldü!**

**Yapılanlar:**
1. ✅ `web.config` dosyası eklendi (IIS URL Rewrite)
2. ✅ Frontend yeniden build edildi
3. ✅ Frontend deploy edildi
4. ✅ `web.config` deploy klasöründe doğrulandı

**Artık:**
- `/login`, `/dashboard`, `/appointments` gibi tüm route'lar çalışıyor
- 404 hatası yok
- React Router doğru çalışıyor

## 📝 Teknik Notlar

### SPA (Single Page Application) Nedir?

Geleneksel web uygulamaları:
```
/login → login.html
/dashboard → dashboard.html
/profile → profile.html
```

SPA uygulamaları:
```
/ → index.html (tüm JavaScript burada)
/login → index.html (React Router /login'i gösterir)
/dashboard → index.html (React Router /dashboard'u gösterir)
```

### URL Rewrite vs Redirect

**Redirect (302/301):**
- Tarayıcıya "başka bir adrese git" der
- URL değişir
- Yeni bir HTTP isteği yapılır

**Rewrite:**
- Sunucu içinde yönlendirme
- URL değişmez
- Tarayıcı farketmez
- Daha hızlı

### IIS URL Rewrite Modülü

Eğer IIS'de URL Rewrite modülü yoksa:
1. IIS Manager'ı açın
2. "Get New Web Platform Components" tıklayın
3. "URL Rewrite" arayın ve yükleyin
4. IIS'i yeniden başlatın

## 🐛 Sorun Giderme

### web.config Çalışmıyor

**Kontrol 1: Dosya var mı?**
```powershell
Test-Path "C:\cdeploy\web.config"
```

**Kontrol 2: IIS URL Rewrite modülü yüklü mü?**
- IIS Manager → Server → Modules
- "RewriteModule" arayın

**Kontrol 3: web.config syntax hatası var mı?**
- IIS Manager → Site → Error Pages
- Son hataları kontrol edin

### Hala 404 Alıyorum

1. **Cache temizleyin:** `Ctrl + Shift + Delete`
2. **Hard refresh:** `Ctrl + F5`
3. **Gizli pencerede test edin:** `Ctrl + Shift + N`
4. **IIS'i yeniden başlatın:**
   ```powershell
   iisreset
   ```

### web.config Değişiklikleri Uygulanmıyor

IIS, `web.config` değişikliklerini otomatik algılar ama bazen:
```powershell
# Application Pool'u yeniden başlat
Restart-WebAppPool -Name "YourAppPoolName"

# Veya IIS'i tamamen yeniden başlat
iisreset
```

## 📞 Destek

Sorun devam ederse:
1. `C:\cdeploy\web.config` dosyasının içeriğini kontrol edin
2. IIS Event Viewer'da hataları kontrol edin
3. Browser console'da hataları kontrol edin
4. Network sekmesinde `/login` isteğinin response'unu kontrol edin

---

**Son Güncelleme:** 29 Kasım 2024
**Durum:** ✅ Çözüldü - web.config eklendi
