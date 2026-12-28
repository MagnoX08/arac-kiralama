namespace arackira.Services
{
    /// <summary>
    /// Telefon tarayicisi icin %100 ucretsiz, tarayici ici OCR (Tesseract.js + yerel fallback) ve
    /// modern yuksek kontrastli mobil web arayuzunu uretir.
    /// </summary>
    public static class MobilWebSayfasi
    {
        public static string HtmlGetir()
        {
            return @"<!DOCTYPE html>
<html lang=""tr"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no"" />
  <title>AKIRA // FLEET Mobil</title>
  <script src=""https://cdn.jsdelivr.net/npm/tesseract.js@5/dist/tesseract.min.js""></script>
  <style>
    :root {
      --bg: #0f172a; --card: #1e293b; --nav: #0b1120; --accent: #f59e0b;
      --text: #f8fafc; --muted: #94a3b8; --ok: #10b981; --err: #ef4444; --border: #334155;
    }
    * { box-sizing: border-box; font-family: 'Segoe UI', system-ui, -apple-system, sans-serif; }
    body { margin: 0; background: var(--bg); color: var(--text); padding: 14px; }
    .wrap { max-width: 560px; margin: 0 auto; }
    .header { display: flex; justify-content: space-between; align-items: center; background: var(--nav); padding: 14px 16px; border-radius: 14px; border: 1px solid var(--border); margin-bottom: 14px; }
    .brand { color: var(--accent); font-weight: 800; letter-spacing: .8px; font-size: 1.08rem; }
    .badge { font-size: .78rem; padding: 4px 10px; border-radius: 999px; background: var(--card); color: var(--muted); border: 1px solid var(--border); font-weight: 600; }
    .status-pill { display: inline-block; padding: 3px 10px; border-radius: 999px; font-size: .78rem; font-weight: 700; }
    .st-1 { background: rgba(16,185,129,.18); color: #34d399; border: 1px solid #10b981; }
    .st-2 { background: rgba(245,158,11,.18); color: #fbbf24; border: 1px solid #f59e0b; }
    .st-3 { background: rgba(239,68,68,.18); color: #f87171; border: 1px solid #ef4444; }
    .card { background: var(--card); border: 1px solid var(--border); border-radius: 14px; padding: 16px; margin-bottom: 14px; }
    .card-highlight { border: 1.5px solid var(--accent); background: linear-gradient(180deg, rgba(245,158,11,.08), rgba(30,41,59,1)); }
    h2, h3 { margin: 0 0 10px 0; font-size: 1.05rem; color: var(--accent); }
    label { display: block; font-size: .84rem; color: var(--muted); margin: 10px 0 4px; }
    input, select { width: 100%; padding: 11px 12px; border-radius: 10px; border: 1px solid var(--border); background: var(--nav); color: var(--text); font-size: .96rem; }
    button, .file-btn { width: 100%; padding: 12px 14px; border: 0; border-radius: 10px; font-weight: 700; font-size: .95rem; cursor: pointer; margin-top: 10px; display: block; text-align: center; }
    .btn-primary { background: var(--accent); color: #0b1120; }
    .btn-sec { background: #334155; color: var(--text); }
    .btn-ok { background: #10b981; color: #052e16; }
    .btn-warn { background: #eab308; color: #1c1917; }
    .btn-danger { background: #ef4444; color: #fff; }
    .grid2 { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; }
    .hidden { display: none !important; }
    .msg { padding: 10px 12px; border-radius: 10px; margin-top: 10px; font-size: .88rem; line-height: 1.38; }
    .msg-ok { background: rgba(16,185,129,.15); border: 1px solid var(--ok); color: #34d399; }
    .msg-err { background: rgba(239,68,68,.15); border: 1px solid var(--err); color: #f87171; }
    .msg-warn { background: rgba(245,158,11,.15); border: 1px solid var(--accent); color: var(--accent); }
    video, canvas, .preview-img { width: 100%; border-radius: 10px; background: #000; margin-top: 10px; max-height: 240px; object-fit: contain; border: 1px solid var(--border); }
    .list-item { background: var(--nav); border: 1px solid var(--border); border-radius: 10px; padding: 12px; margin-top: 8px; font-size: .9rem; line-height: 1.45; }
    .chip { display: inline-block; background: var(--accent); color: #0b1120; padding: 5px 11px; border-radius: 999px; font-weight: 700; font-size: .82rem; margin: 6px 6px 0 0; cursor: pointer; font-family: Consolas, 'Courier New', monospace; }
  </style>
</head>
<body>
<div class=""wrap"">
  <div class=""header"">
    <div class=""brand"">AKIRA // FLEET</div>
    <div class=""badge"" id=""hdrRole"">Misafir</div>
  </div>

  <!-- Her zaman gorunur PC Girisi Onay Karti -->
  <div class=""card card-highlight"" id=""desktopApproveCard"">
    <h2>PC Girisini Telefondan Onayla</h2>
    <p style=""font-size:.84rem;color:var(--muted);margin:0 0 8px"">
      Masaustu giris kodunu girin veya QR ile acin. Guvenlik geregi rol parolasi dogrulanir (telefonda aktif oturum varsa parola bos birakilabilir).
    </p>
    <label>PC Giris Kodu (6 Hane)</label>
    <input type=""text"" id=""pcCodeInput"" maxlength=""6"" placeholder=""Orn: 482910"" />
    <label>Rol</label>
    <select id=""pcRole"" onchange=""rolAlaniGuncelle('pc')"">
      <option value=""Yonetici"">Yonetici</option>
      <option value=""Musteri"">Musteri (Ehliyet No + Parola)</option>
    </select>
    <div id=""pcEhliyetWrap"" class=""hidden"">
      <label>Ehliyet No</label>
      <input type=""text"" id=""pcEhliyet"" placeholder=""Orn: EH100201"" oninput=""this.value=this.value.toUpperCase()"" />
    </div>
    <label>Ad Soyad</label>
    <input type=""text"" id=""pcUser"" value=""Mobil Operator"" />
    <label>Parola</label>
    <input type=""password"" id=""pcPass"" placeholder=""Rol veya musteri parolasi"" />
    <button class=""btn-primary"" onclick=""pcGirisiOnayla()"">PC Girisini Onayla &amp; Baglan</button>
    <button class=""btn-sec hidden"" id=""btnKodKontrol"" onclick=""pcKodDurumKontrol()"">Kod Durumunu Kontrol Et</button>
    <div id=""pcApproveMsg""></div>
  </div>

  <div class=""card"" id=""loginCard"">
    <h2>Yerel Ag Girisi</h2>
    <p style=""font-size:.84rem;color:var(--muted);margin:0 0 8px"">Ayni Wi-Fi / LAN uzerinden guvenli oturum.</p>
    <label>Rol Secimi</label>
    <select id=""loginRole"" onchange=""rolAlaniGuncelle('login')"">
      <option value=""Yonetici"">Yonetici (Plaka Tarama &amp; Filo)</option>
      <option value=""Musteri"">Musteri (Ehliyet No + Parola)</option>
    </select>
    <div id=""loginEhliyetWrap"" class=""hidden"">
      <label>Ehliyet No</label>
      <input type=""text"" id=""loginEhliyet"" placeholder=""Orn: EH100201"" oninput=""this.value=this.value.toUpperCase()"" />
    </div>
    <label>Parola</label>
    <input type=""password"" id=""loginPass"" placeholder=""Parola"" />
    <button class=""btn-primary"" onclick=""girisYap()"">Giris Yap</button>
    <hr style=""border:0;border-top:1px solid var(--border);margin:14px 0"" />
    <label>Veya PC Oturum Kodu (6 Haneli)</label>
    <input type=""text"" id=""syncCode"" maxlength=""6"" placeholder=""Orn: 482910"" />
    <button class=""btn-sec"" onclick=""kodIleSenkronize()"">PC Kodu ile Esles</button>
    <div id=""loginMsg""></div>
  </div>

  <div id=""appArea"" class=""hidden"">
    <div class=""card"" id=""adminScanCard"">
      <h2>Telefon Kamerasi ile Plaka Okuma</h2>
      <p style=""font-size:.83rem;color:var(--muted);margin:0 0 6px"">
        HTTP uzerinden en guvenilir yontem <b>Fotograf Cek / Galeriden Sec</b> butonudur.
      </p>
      <label style=""margin:0"">
        <span class=""file-btn btn-primary"">Fotograf Cek / Galeriden Sec</span>
        <input type=""file"" accept=""image/*"" capture=""environment"" style=""display:none"" onchange=""dosyadanOcr(this)"" />
      </label>
      <button class=""btn-sec"" onclick=""kameraBaslat()"">Canli Kamera Ac (Opsiyonel)</button>
      <video id=""camVideo"" class=""hidden"" autoplay playsinline muted></video>
      <button id=""btnSnap"" class=""btn-primary hidden"" onclick=""karedenOcr()"">Kareyi Yakala &amp; Plaka Oku</button>
      <img id=""platePreview"" class=""preview-img hidden"" alt=""Plaka Onizleme"" />
      <canvas id=""ocrCanvas"" class=""hidden""></canvas>
      <div id=""ocrStatus""></div>

      <label>Okunan / Duzeltilecek Plaka</label>
      <input type=""text"" id=""plakaInput"" placeholder=""Orn: 34AKR101"" oninput=""this.value=this.value.toUpperCase()"" />
      <div id=""plakaChips"">
        <span class=""chip"" onclick=""plakaTemizle()"">Bosluk/Tire Temizle</span>
        <span class=""chip"" onclick=""ciftYonDegistir('O','0')"">O &harr; 0</span>
        <span class=""chip"" onclick=""ciftYonDegistir('I','1')"">I &harr; 1</span>
        <span class=""chip"" onclick=""ciftYonDegistir('B','8')"">B &harr; 8</span>
      </div>
      <div id=""plakaUyari""></div>
      <button class=""btn-primary"" onclick=""plakaSorgula()"">Plakayi Dogrula &amp; Araci Bul</button>
      <div id=""aracSonuc""></div>

      <div id=""aksiyonPanel"" class=""hidden"">
        <h3>Secenekli Durum Guncelleme</h3>
        <div class=""grid2"">
          <button class=""btn-ok"" onclick=""aksiyonGonder('MUSAIT_YAP')"">Musait Yap</button>
          <button class=""btn-primary"" onclick=""altFormAc('kirala')"">Kiraya Ver</button>
          <button class=""btn-warn"" onclick=""altFormAc('teslim')"">Teslim Al</button>
          <button class=""btn-danger"" onclick=""altFormAc('bakim')"">Bakima Al</button>
        </div>

        <div id=""formKirala"" class=""hidden"" style=""margin-top:10px"">
          <label>Musteri</label><select id=""kMusteri""></select>
          <div class=""grid2"">
            <div><label>Alis Tarihi</label><input type=""date"" id=""kAlis"" /></div>
            <div><label>Iade Tarihi</label><input type=""date"" id=""kIade"" /></div>
          </div>
          <label>Odeme Yontemi</label>
          <select id=""kOdeme""><option>Kredi Karti</option><option>Nakit</option><option>Havale/EFT</option></select>
          <button class=""btn-primary"" onclick=""plakaKirala()"">Kiralamayi Onayla</button>
        </div>

        <div id=""formTeslim"" class=""hidden"" style=""margin-top:10px"">
          <label>Gercek Iade Tarihi</label><input type=""date"" id=""tIade"" />
          <label>Yakit / Hasar Ek Ucret (TL)</label><input type=""number"" id=""tEk"" value=""0"" min=""0"" />
          <label>Yakit / Hasar Notu</label><input type=""text"" id=""tNot"" placeholder=""Sorunsuz teslim"" />
          <button class=""btn-warn"" onclick=""plakaTeslim()"">Teslim Al &amp; Kapat</button>
        </div>

        <div id=""formBakim"" class=""hidden"" style=""margin-top:10px"">
          <label>Bakim Aciklamasi</label><input type=""text"" id=""bNot"" placeholder=""Periyodik bakim"" />
          <label>Tahmini Maliyet (TL)</label><input type=""number"" id=""bMaliyet"" value=""0"" min=""0"" />
          <button class=""btn-danger"" onclick=""plakaBakim()"">Bakima Al</button>
        </div>
      </div>
      <div id=""aksiyonMsg""></div>
    </div>

    <div class=""card"">
      <h2>Filo / Musait Araclar</h2>
      <button class=""btn-sec"" onclick=""araclariYukle()"">Listeyi Yenile</button>
      <div id=""aracListesi""></div>
    </div>

    <div class=""card"" id=""musteriKiraCard"">
      <h2>Hizli Kiralama Talebi</h2>
      <div id=""musteriKimlikBilgi"" class=""msg msg-ok hidden""></div>
      <label>Musait Arac</label><select id=""mArac""></select>
      <div id=""mMusteriWrap""><label>Musteri</label><select id=""mMusteri""></select></div>
      <div class=""grid2"">
        <div><label>Alis</label><input type=""date"" id=""mAlis"" /></div>
        <div><label>Iade</label><input type=""date"" id=""mIade"" /></div>
      </div>
      <button class=""btn-primary"" onclick=""musteriKirala()"">Kiralama Olustur</button>
      <div id=""mKiraMsg""></div>
    </div>

    <div class=""card hidden"" id=""musterimCard"">
      <h2>Kiralamalarim &amp; Parola Guncelle</h2>
      <button class=""btn-sec"" onclick=""musteriKiralamalarimYukle()"">Kiralamalarimi Yenile</button>
      <div id=""musterimKiralamalar""></div>
      <hr style=""border:0;border-top:1px solid var(--border);margin:12px 0"" />
      <label>Mevcut Parola</label><input type=""password"" id=""eskiSifre"" />
      <label>Yeni Parola (En az 6 karakter)</label><input type=""password"" id=""yeniSifre"" />
      <button class=""btn-sec"" onclick=""musteriSifreDegistir()"">Parolami Guncelle</button>
      <div id=""sifreMsg""></div>
    </div>

    <div class=""card"" id=""logCard"">
      <h2>Son Islem Loglari (Yonetici)</h2>
      <button class=""btn-sec"" onclick=""loglariYukle()"">Loglari Getir</button>
      <div id=""logListesi""></div>
    </div>

    <button class=""btn-sec"" onclick=""cikisYap()"">Oturumu Kapat</button>
  </div>
</div>

<script>
let token = '';
let aktifRol = '';
let sonKonum = null;
let camStream = null;
let seciliPlaka = '';
let bekleyenPcKodu = '';

(function init(){
  const today = new Date().toISOString().slice(0,10);
  const plus3 = new Date(Date.now()+3*86400000).toISOString().slice(0,10);
  ['kAlis','tIade','mAlis'].forEach(id => { const el=document.getElementById(id); if(el) el.value=today; });
  ['kIade','mIade'].forEach(id => { const el=document.getElementById(id); if(el) el.value=plus3; });

  const params = new URLSearchParams(window.location.search);
  const lc = params.get('loginCode');
  if (lc && lc.trim()) {
    bekleyenPcKodu = lc.trim();
    document.getElementById('pcCodeInput').value = bekleyenPcKodu;
    document.getElementById('pcPass').focus();
  }

  if (navigator.geolocation) {
    navigator.geolocation.getCurrentPosition(p => {
      sonKonum = { lat: p.coords.latitude, lon: p.coords.longitude };
    }, () => {});
  }
})();

function escapeHtml(str) {
  if (str === null || str === undefined) return '';
  return String(str)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/""/g, '&quot;')
    .replace(/'/g, '&#39;');
}

async function api(url, method='GET', body=null) {
  const headers = { 'Content-Type': 'application/json' };
  if (token) headers['Authorization'] = 'Bearer ' + token;
  if (sonKonum) {
    headers['X-Geo-Lat'] = String(sonKonum.lat);
    headers['X-Geo-Lon'] = String(sonKonum.lon);
  }
  const res = await fetch(url, { method, headers, body: body ? JSON.stringify(body) : null });
  const data = await res.json().catch(() => ({ hata: 'Sunucu yaniti okunamadi.' }));
  if (!res.ok) throw new Error(data.hata || ('HTTP ' + res.status));
  return data;
}

function showMsg(elId, text, type='ok') {
  const el = document.getElementById(elId);
  if (!el) return;
  el.innerHTML = text ? `<div class=""msg msg-${escapeHtml(type)}"">${escapeHtml(text)}</div>` : '';
}

function rolAlaniGuncelle(onEk) {
  const rol = document.getElementById(onEk + 'Role').value;
  document.getElementById(onEk + 'EhliyetWrap').classList.toggle('hidden', rol !== 'Musteri');
}

async function pcGirisiOnayla() {
  try {
    const kod = (document.getElementById('pcCodeInput').value || bekleyenPcKodu || '').trim();
    if (!kod) {
      showMsg('pcApproveMsg', 'Lutfen PC ekranindaki 6 haneli giris kodunu yazin.', 'err');
      document.getElementById('pcCodeInput').focus();
      return;
    }
    const r = await api('/api/auth/desktop-approve', 'POST', {
      code: kod,
      rol: document.getElementById('pcRole').value,
      ehliyetNo: document.getElementById('pcEhliyet').value,
      kullaniciAdi: document.getElementById('pcUser').value,
      parola: document.getElementById('pcPass').value,
      lat: sonKonum?.lat ?? null,
      lon: sonKonum?.lon ?? null
    });
    document.getElementById('btnKodKontrol').classList.add('hidden');
    showMsg('pcApproveMsg', r.mesaj + ' PC ve mobil oturum aciliyor...', 'ok');
    oturumAc(r);
  } catch (e) {
    document.getElementById('btnKodKontrol').classList.remove('hidden');
    showMsg('pcApproveMsg', e.message + ' (PC ekranindan yeni kod uretip tekrar deneyebilirsiniz.)', 'err');
  }
}

async function pcKodDurumKontrol() {
  try {
    const kod = (document.getElementById('pcCodeInput').value || '').trim();
    if (!kod) return;
    const r = await api('/api/auth/desktop-status?code=' + encodeURIComponent(kod));
    if (r.suresiDoldu) showMsg('pcApproveMsg', 'Kodun suresi dolmus. PC ekranindan yeni kod uretin.', 'err');
    else if (r.onaylandi) showMsg('pcApproveMsg', 'Bu kod zaten onaylanmis.', 'ok');
    else showMsg('pcApproveMsg', 'Kod gecerli ve onay bekliyor. Parolayi girip onaylayabilirsiniz.', 'warn');
  } catch (e) { showMsg('pcApproveMsg', e.message, 'err'); }
}

async function girisYap() {
  try {
    const rol = document.getElementById('loginRole').value;
    const parola = document.getElementById('loginPass').value;
    const ehliyetNo = document.getElementById('loginEhliyet').value;
    const r = await api('/api/auth/login', 'POST', { rol, ehliyetNo, parola, lat: sonKonum?.lat ?? null, lon: sonKonum?.lon ?? null });
    oturumAc(r);
  } catch (e) { showMsg('loginMsg', e.message, 'err'); }
}

async function kodIleSenkronize() {
  try {
    const kod = document.getElementById('syncCode').value.trim();
    const r = await api('/api/auth/sync', 'POST', { kod, lat: sonKonum?.lat ?? null, lon: sonKonum?.lon ?? null });
    oturumAc(r);
  } catch (e) {
    const kod = document.getElementById('syncCode').value.trim();
    if (e.message && e.message.indexOf('PC giris onay kodudur') >= 0 && kod) {
      document.getElementById('pcCodeInput').value = kod;
      document.getElementById('pcPass').focus();
      showMsg('pcApproveMsg', 'Kod yukaridaki PC Giris Onay kartina aktarildi. Parolayi girip onaylayin.', 'warn');
      window.scrollTo({ top: 0, behavior: 'smooth' });
      return;
    }
    showMsg('loginMsg', e.message, 'err');
  }
}

let aktifMusteriId = 0;

function oturumAc(r) {
  token = r.token;
  aktifRol = r.rol;
  aktifMusteriId = r.musteriId || 0;
  document.getElementById('hdrRole').textContent = `${r.rol} (${r.kisaKod})`;
  document.getElementById('loginCard').classList.add('hidden');
  document.getElementById('desktopApproveCard').classList.add('hidden');
  document.getElementById('appArea').classList.remove('hidden');
  const yoneticiMi = aktifRol === 'Yonetici';
  document.getElementById('adminScanCard').classList.toggle('hidden', !yoneticiMi);
  document.getElementById('logCard').classList.toggle('hidden', !yoneticiMi);
  document.getElementById('mMusteriWrap').classList.toggle('hidden', !yoneticiMi);
  document.getElementById('musterimCard').classList.toggle('hidden', yoneticiMi);
  const bilgiEl = document.getElementById('musteriKimlikBilgi');
  if (!yoneticiMi && r.adSoyad) {
    bilgiEl.textContent = `Hos geldin, ${r.adSoyad} (${r.ehliyetNo || ''}) — Resmi surucu belgesi servisi bagli degil (yerel kayit dogrulamasi).`;
    bilgiEl.classList.remove('hidden');
  } else {
    bilgiEl.classList.add('hidden');
  }
  araclariYukle();
  if (yoneticiMi) { musterileriYukle('kMusteri'); musterileriYukle('mMusteri'); loglariYukle(); }
  else { musteriKiralamalarimYukle(); }
}

function cikisYap() {
  token = ''; aktifRol = '';
  document.getElementById('appArea').classList.add('hidden');
  document.getElementById('loginCard').classList.remove('hidden');
  if (camStream) { camStream.getTracks().forEach(t => t.stop()); camStream = null; }
}

async function kameraBaslat() {
  try {
    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia)
      throw new Error('Bu tarayicida HTTP uzerinden canli kamera desteklenmiyor. Yukaridaki Fotograf Cek / Galeriden Sec butonunu kullanin.');
    camStream = await navigator.mediaDevices.getUserMedia({ video: { facingMode: 'environment' } });
    const v = document.getElementById('camVideo');
    v.srcObject = camStream;
    v.classList.remove('hidden');
    document.getElementById('btnSnap').classList.remove('hidden');
  } catch (e) { showMsg('ocrStatus', e.message, 'warn'); }
}

async function karedenOcr() {
  const v = document.getElementById('camVideo');
  const c = document.getElementById('ocrCanvas');
  c.width = v.videoWidth || 640; c.height = v.videoHeight || 360;
  c.getContext('2d').drawImage(v, 0, 0, c.width, c.height);
  const prev = document.getElementById('platePreview');
  prev.src = c.toDataURL('image/png');
  prev.classList.remove('hidden');
  await goruntudenOcrCalistir(c);
}

async function dosyadanOcr(inp) {
  if (!inp.files || !inp.files[0]) return;
  const url = URL.createObjectURL(inp.files[0]);
  const prev = document.getElementById('platePreview');
  prev.src = url;
  prev.classList.remove('hidden');

  const img = new Image();
  img.onload = async () => {
    const c = document.getElementById('ocrCanvas');
    c.width = img.width; c.height = img.height;
    c.getContext('2d').drawImage(img, 0, 0);
    await goruntudenOcrCalistir(c);
  };
  img.src = url;
}

let _ocrWorker = null;

function goruntuOnIsle(kaynakCanvas, mod, esikle) {
  const w = kaynakCanvas.width;
  const h = kaynakCanvas.height;
  let sx = 0, sy = 0, sw = w, sh = h;
  if (mod === 'alt45') {
    sx = Math.floor(w * 0.04); sy = Math.floor(h * 0.48);
    sw = Math.max(80, Math.floor(w * 0.92)); sh = Math.max(50, Math.floor(h * 0.44));
  } else if (mod === 'orta') {
    sx = Math.floor(w * 0.04); sy = Math.floor(h * 0.25);
    sw = Math.max(80, Math.floor(w * 0.92)); sh = Math.max(50, Math.floor(h * 0.45));
  } else if (mod === 'dar') {
    sx = Math.floor(w * 0.08); sy = Math.floor(h * 0.35);
    sw = Math.max(80, Math.floor(w * 0.84)); sh = Math.max(40, Math.floor(h * 0.28));
  }

  const out = document.createElement('canvas');
  const maxW = 1280;
  const scale = sw > maxW ? (maxW / sw) : (sw < 640 ? Math.min(2.0, 640 / sw) : 1.0);
  out.width = Math.max(80, Math.round(sw * scale));
  out.height = Math.max(40, Math.round(sh * scale));
  const ctx = out.getContext('2d');
  ctx.imageSmoothingEnabled = true;
  ctx.drawImage(kaynakCanvas, sx, sy, sw, sh, 0, 0, out.width, out.height);

  if (mod === 'ham') return out;

  // Gri tonlama + kontrast germe (+ istege bagli Otsu ikili esikleme)
  const imgData = ctx.getImageData(0, 0, out.width, out.height);
  const d = imgData.data;
  const n = out.width * out.height;
  let minG = 255, maxG = 0;
  const gri = new Uint8Array(n);
  const hist = new Uint32Array(256);
  for (let i = 0, q = 0; i < d.length; i += 4, q++) {
    const g = (d[i] * 0.299 + d[i+1] * 0.587 + d[i+2] * 0.114) | 0;
    gri[q] = g;
    hist[g]++;
    if (g < minG) minG = g;
    if (g > maxG) maxG = g;
  }

  if (esikle) {
    // Otsu esik degeri (ekran moire ve yansimalarini temizler)
    let toplam = 0;
    for (let t = 0; t < 256; t++) toplam += t * hist[t];
    let topB = 0, wB = 0, maxVar = -1, esik = 128;
    for (let t = 0; t < 256; t++) {
      wB += hist[t];
      if (wB === 0) continue;
      const wF = n - wB;
      if (wF === 0) break;
      topB += t * hist[t];
      const mB = topB / wB;
      const mF = (toplam - topB) / wF;
      const v = wB * wF * (mB - mF) * (mB - mF);
      if (v > maxVar) { maxVar = v; esik = t; }
    }
    for (let i = 0, q = 0; i < d.length; i += 4, q++) {
      const val = gri[q] < esik ? 0 : 255;
      d[i] = d[i+1] = d[i+2] = val;
    }
  } else {
    const aralik = Math.max(1, maxG - minG);
    for (let i = 0, q = 0; i < d.length; i += 4, q++) {
      const val = ((gri[q] - minG) * 255) / aralik;
      d[i] = d[i+1] = d[i+2] = val | 0;
    }
  }
  ctx.putImageData(imgData, 0, 0);
  return out;
}

function rakamDuzelt(s) {
  return s.replace(/O|Q|D/g, '0').replace(/I|L/g, '1').replace(/Z/g, '2').replace(/S/g, '5').replace(/B/g, '8');
}
function harfDuzelt(s) {
  return s.replace(/0/g, 'O').replace(/1/g, 'I').replace(/2/g, 'Z').replace(/5/g, 'S').replace(/8/g, 'B');
}

function trPlakaSkorla(satirHam) {
  const s = (satirHam || '').toUpperCase().replace(/\s+/g, ' ').trim();
  if (!s) return null;

  // 1) En guvenilir: bosluklu/ayrik gercek TR plaka formati (orn: '34 FRK 052', '06 NY 305', '34 DMR 24')
  const ayrik = s.match(/(?:^|[^A-Z0-9])(0[1-9]|[1-7][0-9]|8[01])\s+([A-Z]{1,3})\s+(\d{2,4})(?:$|[^A-Z0-9])/);
  if (ayrik) {
    return { aday: ayrik[1] + ayrik[2] + ayrik[3], bonus: 60, tur: 'tam' };
  }

  // 2) Bitisik temiz TR plaka formati (orn: '34FRK052', bastaki TR temizlenir)
  const temiz = s.replace(/[^A-Z0-9]/g, '').replace(/^TR/, '');
  const bitisik = temiz.match(/(0[1-9]|[1-7][0-9]|8[01])([A-Z]{1,3})(\d{2,4})/);
  if (bitisik) {
    const tamPlaka = bitisik[1] + bitisik[2] + bitisik[3];
    const bonus = tamPlaka.length >= 6 ? 35 : 5;
    return { aday: tamPlaka, bonus, tur: 'bitisik' };
  }

  // 3) Yalnizca en fazla 1-2 karakter OCR duzeltmesiyle eslesen bosluklu desen (orn: '34 FRK O52')
  const parcalar = s.replace(/^TR\s*/, '').split(' ').filter(Boolean);
  if (parcalar.length >= 3) {
    for (let i = 0; i <= parcalar.length - 3; i++) {
      const a0 = parcalar[i].replace(/[^A-Z0-9]/g, '');
      const b0 = parcalar[i + 1].replace(/[^A-Z0-9]/g, '');
      const c0 = parcalar[i + 2].replace(/[^A-Z0-9]/g, '');
      if (a0.length === 2 && b0.length >= 1 && b0.length <= 3 && c0.length >= 2 && c0.length <= 4) {
        const a1 = rakamDuzelt(a0);
        const b1 = harfDuzelt(b0);
        const c1 = rakamDuzelt(c0);
        const fark = [...a0].filter((ch, k) => ch !== a1[k]).length
                   + [...b0].filter((ch, k) => ch !== b1[k]).length
                   + [...c0].filter((ch, k) => ch !== c1[k]).length;
        if (fark <= 2 && /^(0[1-9]|[1-7][0-9]|8[01])$/.test(a1) && /^[A-Z]+$/.test(b1) && /^\d+$/.test(c1)) {
          return { aday: a1 + b1 + c1, bonus: 25 - fark * 8, tur: 'duzeltme' };
        }
      }
    }
  }
  return null;
}

function plakaAdayiCikar(hamMetin) {
  const satirlar = (hamMetin || '').toUpperCase().split(/[\r\n]+/);
  let enIyi = null;
  for (const s of satirlar) {
    const sonuc = trPlakaSkorla(s);
    if (sonuc && (!enIyi || sonuc.bonus > enIyi.bonus)) {
      enIyi = sonuc;
    }
  }
  if (enIyi) return { aday: enIyi.aday, kesin: true, bonus: enIyi.bonus, tur: enIyi.tur };
  return { aday: '', kesin: false, bonus: 0, tur: 'yok' };
}

async function ocrWorkerGetir() {
  if (_ocrWorker) return _ocrWorker;
  _ocrWorker = await Tesseract.createWorker('eng');
  await _ocrWorker.setParameters({ tessedit_char_whitelist: 'ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 ' });
  return _ocrWorker;
}

async function goruntudenOcrCalistir(canvas) {
  showMsg('ocrStatus', 'OCR calisiyor (coklu bolge ve kontrast analizi)...', 'warn');
  try {
    if (typeof Tesseract === 'undefined') {
      showMsg('ocrStatus', 'Cevrimdisi mod veya CDN erisimi yok: Plaka okunamadi, elle girin.', 'err');
      document.getElementById('plakaInput').focus();
      return;
    }

    const worker = await ocrWorkerGetir();
    const denemeler = [
      { img: goruntuOnIsle(canvas, 'dar', true),    psm: '7' },
      { img: goruntuOnIsle(canvas, 'orta', true),   psm: '7' },
      { img: goruntuOnIsle(canvas, 'orta', false),  psm: '11' },
      { img: goruntuOnIsle(canvas, 'alt45', true),  psm: '7' },
      { img: goruntuOnIsle(canvas, 'tam', false),   psm: '6' },
      { img: goruntuOnIsle(canvas, 'ham', false),   psm: '11' }
    ];

    let enIyiAday = '';
    let enIyiSkor = -1;
    let enIyiGuven = 0;
    let sonHam = '';
    for (const d of denemeler) {
      await worker.setParameters({ tessedit_pageseg_mode: d.psm });
      const res = await worker.recognize(d.img);
      const guven = res.data?.confidence ?? 0;
      const metin = (res.data?.text || '').replace(/\s+/g, ' ').trim();
      if (metin && !sonHam) sonHam = metin;
      const sonuc = plakaAdayiCikar(res.data?.text);
      if (sonuc.kesin) {
        const toplamSkor = sonuc.bonus + guven;
        if (toplamSkor > enIyiSkor) {
          enIyiSkor = toplamSkor;
          enIyiGuven = guven;
          enIyiAday = sonuc.aday;
        }
        if (sonuc.tur === 'tam' && guven >= 40) break;
      }
    }

    if (enIyiAday && enIyiSkor >= 45) {
      document.getElementById('plakaInput').value = enIyiAday;
      showMsg('ocrStatus', `OCR aday buldu (${enIyiAday}, guven: %${Math.round(Math.max(0, enIyiGuven))}). Kontrol edip dogrulayin.`, 'ok');
      await plakaSorgula();
    } else {
      const ipucu = sonHam ? ` (Ham: ${sonHam.slice(0, 28)})` : '';
      showMsg('ocrStatus', 'Plaka net okunamadi — kamerayi plakaya yaklastirin veya elle girin.' + ipucu, 'err');
      document.getElementById('plakaInput').focus();
    }
  } catch (e) {
    _ocrWorker = null;
    showMsg('ocrStatus', 'Plaka okunamadi, elle girin. (' + (e.message || 'OCR hatasi') + ')', 'err');
    document.getElementById('plakaInput').focus();
  }
}

function plakaTemizle() {
  const inp = document.getElementById('plakaInput');
  inp.value = inp.value.toUpperCase().replace(/[^A-Z0-9]/g, '');
}

function ciftYonDegistir(harf, rakam) {
  const inp = document.getElementById('plakaInput');
  const val = inp.value.toUpperCase();
  if (val.indexOf(harf) >= 0) inp.value = val.split(harf).join(rakam);
  else inp.value = val.split(rakam).join(harf);
}

async function plakaSorgula() {
  try {
    const ham = document.getElementById('plakaInput').value;
    const r = await api('/api/araclar/plaka?plaka=' + encodeURIComponent(ham));
    seciliPlaka = r.normalizePlaka;
    document.getElementById('plakaInput').value = seciliPlaka;

    let uyariHtml = '';
    if (r.uyarilar && r.uyarilar.length) {
      uyariHtml += `<div class=""msg msg-warn"">${r.uyarilar.map(u => escapeHtml(u)).join('<br/>')}`;
      if (r.oneriler && r.oneriler.length) {
        uyariHtml += '<div>' + r.oneriler.map(o => `<span class=""chip"" onclick=""plakaSec('${escapeHtml(o)}')"">${escapeHtml(o)} Kullan</span>`).join('') + '</div>';
      }
      uyariHtml += '</div>';
    }
    document.getElementById('plakaUyari').innerHTML = uyariHtml;

    if (!r.bulundu) {
      document.getElementById('aracSonuc').innerHTML = `<div class=""msg msg-err"">'${escapeHtml(seciliPlaka)}' plakasi veritabanindaki arac kayitlariyla eslesmedi. Plakayi duzeltin veya filo yonetiminden ekleyin.</div>`;
      document.getElementById('aksiyonPanel').classList.add('hidden');
      return;
    }

    const a = r.arac;
    document.getElementById('aracSonuc').innerHTML = `
      <div class=""list-item"">
        <div style=""display:flex;justify-content:space-between;align-items:center"">
          <b>${escapeHtml(a.plaka)}</b>
          <span class=""status-pill st-${escapeHtml(a.durumKodu)}"">${escapeHtml(a.durumAdi)}</span>
        </div>
        ${escapeHtml(a.markaModel)} (${escapeHtml(a.turAdi)}, ${escapeHtml(a.yil)})<br/>
        Gunluk Baz: <b>${escapeHtml(a.gunlukFiyat)} TL</b>
        ${r.aktifKiralama ? `<br/>Aktif Musteri: <b>${escapeHtml(r.aktifKiralama.musteri)}</b> (Iade: ${escapeHtml(r.aktifKiralama.planlananIade)})` : ''}
      </div>`;
    document.getElementById('aksiyonPanel').classList.remove('hidden');
    showMsg('aksiyonMsg', '');
  } catch (e) { showMsg('aksiyonMsg', e.message, 'err'); }
}

function plakaSec(p) {
  document.getElementById('plakaInput').value = p;
  plakaSorgula();
}

function altFormAc(ad) {
  ['formKirala','formTeslim','formBakim'].forEach(id => document.getElementById(id).classList.add('hidden'));
  if (ad === 'kirala') document.getElementById('formKirala').classList.remove('hidden');
  if (ad === 'teslim') document.getElementById('formTeslim').classList.remove('hidden');
  if (ad === 'bakim') document.getElementById('formBakim').classList.remove('hidden');
}

async function aksiyonGonder(aksiyon, ekstra = {}) {
  try {
    const r = await api('/api/plaka/aksiyon', 'POST', { plaka: seciliPlaka, aksiyon, ...ekstra });
    showMsg('aksiyonMsg', r.mesaj, 'ok');
    await plakaSorgula();
    await araclariYukle();
    if (aktifRol === 'Yonetici') await loglariYukle();
  } catch (e) { showMsg('aksiyonMsg', e.message, 'err'); }
}

function plakaKirala() {
  aksiyonGonder('KIRAYA_VER', {
    musteriId: Number(document.getElementById('kMusteri').value),
    alisTarihi: document.getElementById('kAlis').value,
    planlananIade: document.getElementById('kIade').value,
    odemeYontemi: document.getElementById('kOdeme').value
  });
}

function plakaTeslim() {
  aksiyonGonder('TESLIM_AL', {
    gercekIade: document.getElementById('tIade').value,
    ekUcret: Number(document.getElementById('tEk').value || 0),
    notlar: document.getElementById('tNot').value
  });
}

function plakaBakim() {
  aksiyonGonder('BAKIMA_AL', {
    notlar: document.getElementById('bNot').value,
    bakimMaliyeti: Number(document.getElementById('bMaliyet').value || 0)
  });
}

async function araclariYukle() {
  try {
    const r = await api('/api/araclar');
    document.getElementById('aracListesi').innerHTML = r.araclar.map(a =>
      `<div class=""list-item""><div style=""display:flex;justify-content:space-between;align-items:center""><b>${escapeHtml(a.plaka)}</b><span class=""status-pill st-${escapeHtml(a.durumKodu)}"">${escapeHtml(a.durumAdi)}</span></div>${escapeHtml(a.markaModel)} (${escapeHtml(a.turAdi)}) | Gunluk: ${escapeHtml(a.gunlukFiyat)} TL</div>`
    ).join('');
    const sel = document.getElementById('mArac');
    sel.innerHTML = r.araclar.filter(a => a.durumKodu === 1).map(a => `<option value=""${escapeHtml(a.aracId)}"">${escapeHtml(a.plaka)} - ${escapeHtml(a.markaModel)} (${escapeHtml(a.gunlukFiyat)} TL)</option>`).join('');
  } catch (e) {
    document.getElementById('aracListesi').innerHTML = `<div class=""msg msg-err"">Arac listesi yuklenemedi: ${escapeHtml(e.message)}</div>`;
  }
}

async function musterileriYukle(selectId) {
  try {
    const r = await api('/api/musteriler');
    document.getElementById(selectId).innerHTML = r.musteriler.map(m => `<option value=""${escapeHtml(m.musteriId)}"">${escapeHtml(m.adSoyad)} (${escapeHtml(m.ehliyetNo)})</option>`).join('');
  } catch (e) {}
}

async function musteriKirala() {
  try {
    const aracId = Number(document.getElementById('mArac').value);
    if (!aracId) {
      showMsg('mKiraMsg', 'Musait arac bulunamadi.', 'err');
      return;
    }
    const musteriId = aktifRol === 'Musteri' ? aktifMusteriId : Number(document.getElementById('mMusteri').value);
    const r = await api('/api/kiralama', 'POST', {
      aracId,
      musteriId,
      alisTarihi: document.getElementById('mAlis').value,
      planlananIade: document.getElementById('mIade').value,
      odemeYontemi: 'Kredi Karti'
    });
    showMsg('mKiraMsg', r.mesaj, 'ok');
    araclariYukle();
    if (aktifRol === 'Musteri') musteriKiralamalarimYukle();
  } catch (e) { showMsg('mKiraMsg', e.message, 'err'); }
}

async function musteriKiralamalarimYukle() {
  try {
    const r = await api('/api/musterim/kiralamalar');
    document.getElementById('musterimKiralamalar').innerHTML = r.kiralamalar.length
      ? r.kiralamalar.map(k => `<div class=""list-item""><b>${escapeHtml(k.plaka)}</b> - ${escapeHtml(k.arac)}<br/>${escapeHtml(k.alis)} &rarr; ${escapeHtml(k.iade)} | <b>${escapeHtml(k.durum)}</b> | ${escapeHtml(k.tutar)} TL</div>`).join('')
      : '<div class=""msg msg-warn"">Henuz kiralama kaydiniz bulunmuyor.</div>';
  } catch (e) { showMsg('musterimKiralamalar', e.message, 'err'); }
}

async function musteriSifreDegistir() {
  try {
    const r = await api('/api/musterim/sifre', 'POST', {
      eskiSifre: document.getElementById('eskiSifre').value,
      yeniSifre: document.getElementById('yeniSifre').value
    });
    document.getElementById('eskiSifre').value = '';
    document.getElementById('yeniSifre').value = '';
    showMsg('sifreMsg', r.mesaj, 'ok');
  } catch (e) { showMsg('sifreMsg', e.message, 'err'); }
}

async function loglariYukle() {
  try {
    const r = await api('/api/loglar');
    document.getElementById('logListesi').innerHTML = r.loglar.map(l =>
      `<div class=""list-item""><b>[${escapeHtml(l.kaynak)}] ${escapeHtml(l.islem)}</b><br/>${escapeHtml(l.detay)}<br/><span style=""color:var(--muted)"">${escapeHtml(l.zaman)}</span></div>`
    ).join('');
  } catch (e) {}
}
</script>
</body>
</html>";
        }
    }
}