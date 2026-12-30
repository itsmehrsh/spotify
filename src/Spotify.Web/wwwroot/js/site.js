// Keep the active sidebar link and its sliding background in sync with the URL.
(function () {
    const nav = document.querySelector('.rm-sidebar .rm-nav');
    if (!nav) return;

    const links = Array.from(nav.querySelectorAll('a[data-sidebar-route]'));
    const normalizePath = path => path.replace(/\/+$/, '').toLowerCase() || '/';
    const currentPath = normalizePath(window.location.pathname);
    let activeLink = links.find(link => normalizePath(new URL(link.href).pathname) === currentPath);
    if (!activeLink) return;

    const setActiveLink = link => {
        links.forEach(item => {
            const active = item === link;
            item.classList.toggle('is-active', active);
            if (active) item.setAttribute('aria-current', 'page');
            else item.removeAttribute('aria-current');
        });
        activeLink = link;
    };

    setActiveLink(activeLink);
    nav.classList.add('has-active-indicator');

    const indicator = document.createElement('span');
    indicator.className = 'rm-nav-indicator';
    indicator.setAttribute('aria-hidden', 'true');
    nav.prepend(indicator);

    const measureLink = link => {
        const linkRect = link.getBoundingClientRect();
        const navRect = nav.getBoundingClientRect();
        return {
            top: linkRect.top - navRect.top + nav.scrollTop,
            height: linkRect.height
        };
    };

    const positionIndicator = position => {
        indicator.style.transform = 'translateY(' + position.top + 'px)';
        indicator.style.height = position.height + 'px';
    };

    const storageKey = 'ritmava-sidebar-indicator';
    let previous;
    try {
        previous = JSON.parse(sessionStorage.getItem(storageKey) || 'null');
        sessionStorage.removeItem(storageKey);
    } catch {
        previous = null;
    }

    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const canAnimate = previous && previous.path === currentPath &&
        Date.now() - previous.time < 10000 && !reducedMotion;

    indicator.style.transition = 'none';
    positionIndicator(canAnimate ? previous : measureLink(activeLink));

    // Paint the starting position before enabling the transition.
    requestAnimationFrame(() => requestAnimationFrame(() => {
        indicator.style.removeProperty('transition');
        positionIndicator(measureLink(activeLink));
    }));

    nav.addEventListener('click', event => {
        const link = event.target.closest('a[data-sidebar-route]');
        if (!link || !nav.contains(link) || event.defaultPrevented ||
            event.button !== 0 || event.ctrlKey || event.metaKey ||
            event.shiftKey || event.altKey || link.target || link.hasAttribute('download')) return;

        const destination = new URL(link.href);
        if (destination.origin !== window.location.origin || link === activeLink) return;

        const position = measureLink(activeLink);
        try {
            sessionStorage.setItem(storageKey, JSON.stringify({
                path: normalizePath(destination.pathname),
                top: position.top,
                height: position.height,
                time: Date.now()
            }));
        } catch {
            // Keep normal navigation available when storage is disabled.
        }

        setActiveLink(link);
        positionIndicator(measureLink(link));
    });

    window.addEventListener('resize', () => positionIndicator(measureLink(activeLink)));
    window.addEventListener('pageshow', event => {
        if (event.persisted) {
            const link = links.find(item => normalizePath(new URL(item.href).pathname) ===
                normalizePath(window.location.pathname));
            if (link) {
                setActiveLink(link);
                positionIndicator(measureLink(link));
            }
        }
    });
})();

// Shared theme, quick menu, and dashboard preview controls.
(function () {
    const root = document.documentElement;
    const themeButton = document.getElementById('themeToggleBtn');

    themeButton?.addEventListener('click', () => {
        const next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        root.setAttribute('data-theme', next);

        const icon = document.getElementById('themeIcon');
        const label = document.getElementById('themeLabel');
        if (icon) icon.textContent = next === 'dark' ? 'light_mode' : 'dark_mode';
        if (label) label.textContent = next === 'dark' ? 'حالت روشن' : 'حالت تیره';
    });

    const menuButton = document.getElementById('quickMenuBtn');
    const menu = document.getElementById('quickMenu');
    if (menuButton && menu) {
        menuButton.addEventListener('click', () => {
            const open = menu.hidden;
            menu.hidden = !open;
            menuButton.setAttribute('aria-expanded', String(open));
        });
    }

    document.querySelectorAll('.js-preview').forEach(button => {
        button.addEventListener('click', () => {
            const icon = button.querySelector('.material-symbols-outlined');
            if (icon) icon.textContent = icon.textContent === 'play_arrow' ? 'pause' : 'play_arrow';
        });
    });

    document.querySelectorAll('.js-dismiss').forEach(button => {
        button.addEventListener('click', () => {
            button.closest('.rm-overview-comment, .rm-comment')?.remove();
        });
    });
})();

// Album details and preview controls. Initialize only when the matching markup is present.
if (
    document.getElementById('cancelDeleteBtn') &&
    document.getElementById('deleteAlbumBtn') &&
    document.getElementById('deleteModal') &&
    document.getElementById('previewBar') &&
    document.getElementById('previewTrackName') &&
    document.getElementById('stopPreviewBtn')
) {
    // UI behavior from _10/code.html
    (function () {
    const bar = document.getElementById('previewBar');
          document.querySelectorAll('.js-play').forEach(btn => {
            btn.addEventListener('click', () => {
              document.getElementById('previewTrackName').textContent = btn.dataset.track;
              bar.hidden = false;
            });
          });
          document.getElementById('stopPreviewBtn').addEventListener('click', () => { bar.hidden = true; });
          document.getElementById('deleteAlbumBtn').addEventListener('click', () => { document.getElementById('deleteModal').hidden = false; });
          document.getElementById('cancelDeleteBtn').addEventListener('click', () => { document.getElementById('deleteModal').hidden = true; });
        })();
}

// Album form preview validation. Initialize only when the matching markup is present.
if (
    document.getElementById('aTitle') &&
    document.getElementById('albumForm') &&
    document.getElementById('saveMsg') &&
    document.getElementById('titleErr') &&
    document.getElementById('albumForm').method.toLowerCase() !== 'post'
) {
    // UI behavior from _8/code.html
    (function () {
    document.getElementById('albumForm').addEventListener('submit', e => {
            e.preventDefault();
            if (!document.getElementById('aTitle').value.trim()) { document.getElementById('titleErr').hidden = false; }
            else { document.getElementById('titleErr').hidden = true; document.getElementById('saveMsg').textContent = 'آلبوم ذخیره شد.'; document.getElementById('saveMsg').classList.add('rm-text-success'); }
          });
        })();
}

// Album table and grid views. Initialize only when the matching markup is present.
if (
    document.getElementById('gridView') &&
    document.getElementById('gvBtn') &&
    document.getElementById('tableView') &&
    document.getElementById('tvBtn')
) {
    // UI behavior from _6/code.html
    (function () {
    const tv = document.getElementById('tableView'), gv = document.getElementById('gridView'), tb = document.getElementById('tvBtn'), gb = document.getElementById('gvBtn');
          tb.addEventListener('click', () => { tv.hidden = false; gv.hidden = true; tb.classList.add('is-active'); gb.classList.remove('is-active'); });
          gb.addEventListener('click', () => { gv.hidden = false; tv.hidden = true; gb.classList.add('is-active'); tb.classList.remove('is-active'); });
        })();
}

// Artist details tabs. Initialize only when the matching markup is present.
if (
    document.getElementById('panelAlbums') &&
    document.getElementById('panelSongs') &&
    document.getElementById('tabAlbums') &&
    document.getElementById('tabSongs')
) {
    // UI behavior from _14/code.html
    (function () {
    const ta = document.getElementById('tabAlbums'), ts = document.getElementById('tabSongs'), pa = document.getElementById('panelAlbums'), ps = document.getElementById('panelSongs');
          ta.addEventListener('click', () => { pa.hidden = false; ps.hidden = true; ta.classList.add('is-active'); ts.classList.remove('is-active'); });
          ts.addEventListener('click', () => { ps.hidden = false; pa.hidden = true; ts.classList.add('is-active'); ta.classList.remove('is-active'); });
        })();
}

// Artist image and form preview controls. Initialize only when the matching markup is present.
if (
    document.getElementById('artistForm') &&
    document.getElementById('artistName') &&
    document.getElementById('imgPh') &&
    document.getElementById('imgPrev') &&
    document.getElementById('nameErr') &&
    document.getElementById('remImgBtn') &&
    document.getElementById('repImgBtn') &&
    document.getElementById('saveMsg') &&
    document.getElementById('artistForm').method.toLowerCase() !== 'post'
) {
    // UI behavior from _4/code.html
    (function () {
    document.getElementById('remImgBtn').addEventListener('click', () => { document.getElementById('imgPrev').hidden = true; document.getElementById('imgPh').hidden = false; });
          document.getElementById('repImgBtn').addEventListener('click', () => { document.getElementById('imgPrev').hidden = false; document.getElementById('imgPh').hidden = true; });
          document.getElementById('artistForm').addEventListener('submit', e => {
            e.preventDefault();
            if (!document.getElementById('artistName').value.trim()) { document.getElementById('nameErr').hidden = false; }
            else { document.getElementById('nameErr').hidden = true; document.getElementById('saveMsg').textContent = 'اطلاعات هنرمند ذخیره شد.'; document.getElementById('saveMsg').classList.add('rm-text-success'); }
          });
        })();
}

// Artist table and grid views. Initialize only when the matching markup is present.
if (
    document.getElementById('gridView') &&
    document.getElementById('gridViewBtn') &&
    document.getElementById('tableView') &&
    document.getElementById('tableViewBtn')
) {
    // UI behavior from _3/code.html
    (function () {
    const tv = document.getElementById('tableView'), gv = document.getElementById('gridView'), tb = document.getElementById('tableViewBtn'), gb = document.getElementById('gridViewBtn');
          tb.addEventListener('click', () => { tv.hidden = false; gv.hidden = true; tb.classList.add('is-active'); gb.classList.remove('is-active'); });
          gb.addEventListener('click', () => { gv.hidden = false; tv.hidden = true; gb.classList.add('is-active'); tb.classList.remove('is-active'); });
        })();
}

// Comment filtering and moderation preview. Initialize only when the matching markup is present.
if (
    document.getElementById('cancelDeleteBtn') &&
    document.getElementById('clearFiltersBtn') &&
    document.getElementById('commentCountBadge') &&
    document.getElementById('confirmDeleteBtn') &&
    document.getElementById('deleteModal') &&
    document.getElementById('deleteTargetAuthor') &&
    document.getElementById('emptyState') &&
    document.getElementById('searchInput') &&
    document.getElementById('songFilter') &&
    document.getElementById('statusFilter') &&
    document.getElementById('tableCard') &&
    document.getElementById('toast') &&
    document.getElementById('toastText')
) {
    // UI behavior from _1/code.html
    (function () {
    const toFa = n => String(n).replace(/\d/g, d => '۰۱۲۳۴۵۶۷۸۹'[d]);
          const searchInput = document.getElementById('searchInput');
          const songFilter = document.getElementById('songFilter');
          const statusFilter = document.getElementById('statusFilter');

          function filterRows() {
            const q = searchInput.value.trim().toLowerCase();
            const s = songFilter.value;
            const st = statusFilter.value;
            let visible = 0;
            document.querySelectorAll('#commentsTbody tr').forEach(tr => {
              const ok = (!q || tr.dataset.author.toLowerCase().includes(q) || tr.dataset.text.toLowerCase().includes(q)) && (!s || tr.dataset.song === s) && (!st || tr.dataset.status === st);
              tr.hidden = !ok;
              if (ok) visible++;
            });
            document.getElementById('commentCountBadge').textContent = toFa(visible) + ' دیدگاه';
            document.getElementById('tableCard').hidden = visible === 0;
            document.getElementById('emptyState').hidden = visible > 0;
          }

          searchInput.addEventListener('input', filterRows);
          songFilter.addEventListener('change', filterRows);
          statusFilter.addEventListener('change', filterRows);
          document.getElementById('clearFiltersBtn').addEventListener('click', () => { searchInput.value = ''; songFilter.value = ''; statusFilter.value = ''; filterRows(); });

          function showToast(msg) {
            document.getElementById('toastText').textContent = msg;
            const t = document.getElementById('toast');
            t.hidden = false;
            setTimeout(() => { t.hidden = true; }, 3000);
          }

          document.querySelectorAll('.js-approve').forEach(btn => {
            btn.addEventListener('click', () => {
              const tr = btn.closest('tr');
              tr.dataset.status = 'منتشرشده';
              const badge = tr.querySelector('.rm-badge');
              badge.className = 'rm-badge rm-status-ok';
              badge.textContent = 'منتشرشده';
              btn.hidden = true;
              showToast('دیدگاه تایید و منتشر شد.');
            });
          });

          const modal = document.getElementById('deleteModal');
          let pendingRow = null;
          document.querySelectorAll('.js-delete').forEach(btn => {
            btn.addEventListener('click', () => {
              pendingRow = btn.closest('tr');
              document.getElementById('deleteTargetAuthor').textContent = btn.dataset.author;
              modal.hidden = false;
            });
          });
          document.getElementById('cancelDeleteBtn').addEventListener('click', () => { modal.hidden = true; });
          document.getElementById('confirmDeleteBtn').addEventListener('click', () => {
            modal.hidden = true;
            if (pendingRow) { pendingRow.remove(); filterRows(); }
            showToast('دیدگاه حذف شد.');
          });
        })();
}

// Design system demonstration controls. Initialize only when the matching markup is present.
if (
    document.getElementById('adminCount') &&
    document.getElementById('adminSearch') &&
    document.getElementById('cancelModalBtn') &&
    document.getElementById('closeModalBtn') &&
    document.getElementById('commentForm') &&
    document.getElementById('commentInput') &&
    document.getElementById('commentList') &&
    document.getElementById('confirmDeleteBtn') &&
    document.getElementById('confirmModal') &&
    document.getElementById('demoPassword') &&
    document.getElementById('docSidebar') &&
    document.getElementById('dropdownMenu') &&
    document.getElementById('dropdownTrigger') &&
    document.getElementById('mobileMenuBtn') &&
    document.getElementById('nextBtn') &&
    document.getElementById('openModalBtn') &&
    document.getElementById('playPauseBtn') &&
    document.getElementById('playPauseIcon') &&
    document.getElementById('playerArt') &&
    document.getElementById('playerArtist') &&
    document.getElementById('playerTitle') &&
    document.getElementById('prevBtn') &&
    document.getElementById('showToastBtn') &&
    document.getElementById('toastContainer') &&
    document.getElementById('toggleMotionBtn') &&
    document.getElementById('togglePwdBtn') &&
    document.getElementById('toggleTransparencyBtn') &&
    document.getElementById('totalTime') &&
    document.getElementById('vpReadout') &&
    document.getElementById('vpStage')
) {
    // UI behavior from rtl/code.html
    (function () {
          const root = document.documentElement;

          // 2. Accessibility Toggles
          const motionBtn = document.getElementById('toggleMotionBtn');
          motionBtn.addEventListener('click', () => {
            const active = root.getAttribute('data-reduced-motion') === 'true';
            root.setAttribute('data-reduced-motion', String(!active));
            motionBtn.setAttribute('aria-pressed', String(!active));
            motionBtn.classList.toggle('rm-btn-primary', !active);
          });

          const transpBtn = document.getElementById('toggleTransparencyBtn');
          transpBtn.addEventListener('click', () => {
            const active = root.getAttribute('data-reduced-transparency') === 'true';
            root.setAttribute('data-reduced-transparency', String(!active));
            transpBtn.setAttribute('aria-pressed', String(!active));
            transpBtn.classList.toggle('rm-btn-primary', !active);
          });

          // 3. Mobile Sidebar Drawer
          const sidebar = document.getElementById('docSidebar');
          document.getElementById('mobileMenuBtn').addEventListener('click', () => {
            sidebar.classList.toggle('is-open');
          });
          document.querySelectorAll('.rm-nav-link').forEach((link) => {
            link.addEventListener('click', () => {
              document.querySelectorAll('.rm-nav-link').forEach((l) => l.classList.remove('is-active'));
              link.classList.add('is-active');
              sidebar.classList.remove('is-open');
            });
          });

          // 4. Toast Helper
          const toastContainer = document.getElementById('toastContainer');
          function showToast(msg) {
            const el = document.createElement('div');
            el.className = 'rm-toast';
            el.innerHTML = '<span class="material-symbols-outlined rm-text-accent">info</span><span></span>';
            el.querySelector('span:last-child').textContent = msg;
            toastContainer.appendChild(el);
            setTimeout(() => el.remove(), 2600);
          }
          document.getElementById('showToastBtn').addEventListener('click', () => {
            showToast('در کتابخانه ریتماوا ذخیره شد');
          });

          // Copy hex pills
          document.querySelectorAll('[data-copy]').forEach((btn) => {
            btn.addEventListener('click', () => {
              const val = btn.getAttribute('data-copy');
              if (navigator.clipboard) navigator.clipboard.writeText(val).catch(() => {});
              showToast('کد رنگ ' + val + ' کپی شد');
            });
          });

          // 5. Tabs, Chips, Segmented Controls & Dropdown
          document.querySelectorAll('#demoTabs .rm-tab').forEach((tab) => {
            tab.addEventListener('click', () => {
              document.querySelectorAll('#demoTabs .rm-tab').forEach((t) => {
                t.classList.remove('is-selected');
                t.setAttribute('aria-selected', 'false');
              });
              tab.classList.add('is-selected');
              tab.setAttribute('aria-selected', 'true');
            });
          });

          document.querySelectorAll('#demoChips .rm-chip').forEach((chip) => {
            chip.addEventListener('click', () => {
              document.querySelectorAll('#demoChips .rm-chip').forEach((c) => c.classList.remove('is-selected'));
              chip.classList.add('is-selected');
            });
          });

          document.querySelectorAll('#demoSegmented .rm-seg-btn').forEach((seg) => {
            seg.addEventListener('click', () => {
              document.querySelectorAll('#demoSegmented .rm-seg-btn').forEach((s) => s.classList.remove('is-selected'));
              seg.classList.add('is-selected');
            });
          });

          const ddTrigger = document.getElementById('dropdownTrigger');
          const ddMenu = document.getElementById('dropdownMenu');
          ddTrigger.addEventListener('click', () => { ddMenu.hidden = !ddMenu.hidden; });
          ddMenu.querySelectorAll('.rm-dropdown-item').forEach((item) => {
            item.addEventListener('click', () => {
              ddTrigger.querySelector('span').textContent = 'مرتب‌سازی: ' + item.textContent.trim();
              ddMenu.hidden = true;
            });
          });

          // 6. Modal Dialog
          const modal = document.getElementById('confirmModal');
          document.getElementById('openModalBtn').addEventListener('click', () => { modal.hidden = false; });
          document.getElementById('closeModalBtn').addEventListener('click', () => { modal.hidden = true; });
          document.getElementById('cancelModalBtn').addEventListener('click', () => { modal.hidden = true; });
          document.getElementById('confirmDeleteBtn').addEventListener('click', () => {
            modal.hidden = true;
            showToast('انتشار از کاتالوگ حذف شد');
          });

          // 7. Password Toggle
          const pwdInput = document.getElementById('demoPassword');
          document.getElementById('togglePwdBtn').addEventListener('click', function () {
            const isPwd = pwdInput.type === 'password';
            pwdInput.type = isPwd ? 'text' : 'password';
            this.querySelector('span').textContent = isPwd ? 'visibility_off' : 'visibility';
          });

          // 8. Music Player & Track List Simulation
          const tracks = [
            { title: 'سایه کهربایی', artist: 'کائل مورو', art: 'https://lh3.googleusercontent.com/aida/ALJJyrCe5AmjsdV9vbOsKbd9qzZSla7BGrd_E_RuECHPCBYUooIsq5KHqQJK-grj_lohjPa8SECsjpQX6OqVeG65WfikfJrYTLD3Lf6iTOqKda6FPvW_Yeex0BTgCcvsLGh6k3jcgyeDikXlFDBNOAvKSCrJVdnOJWacK1J2qrlEZI9jkNRrAs8OEHz4VWMx0iYrqqrq8KRuIX4eu8bWF-_RYyVPbpehrZ0snmi_VFASF8c3-MMIXQ1nPFtDH0XvJHk', duration: '03:42' },
            { title: 'رانش خورشیدی', artist: 'نینا سولیس', art: 'https://lh3.googleusercontent.com/aida/ALJJyrCdQnNZq4KCjPF1sw5kMxPCXfsGGfGVEfUmY6RgkgU-VkE7ziTurQa8Mt7V3Qk7PzqClzMh-n-eX8fekgw-9LMv9RAptgtYznAsct8p7W64NI8sdGHN5b_mj-J4r4pxx58rWY2rkTqklVONh4kk4vqtLrvGYdE1csl9DPpTWgRJ1C9qTJrNyXnLM-h7v5NMOmcpiVXq0slDEh0VpqDhnVEirNtxSbEMJ99D1TFg6z9z2h5Tx_SU7i8Sp3Wt', duration: '04:15' },
            { title: 'سکون ساحلی', artist: 'گروه بندرگاه', art: 'https://lh3.googleusercontent.com/aida/ALJJyrCUoimyjCSsryJ5ZM9nNx5XTfST9MskLK7ZlUL_q854lTtNlnwZkkHbzlKWGy9f0j0l8sdhtPvMViO2EJ-leV1nzmg-TYecdq_zxO51LCaAw0ntgfHHEYSMNe_cen3oLbnuVA3gZ2k88nQDuS0KwIlghW4fVptMWl8IcGXFc5sRLP3IoRT8a0z8NQ41Q674TpEaLAdcjTT3JOhTQG4Ci8Wujwai8Opl3fmMA4gA-G9bTHcQCoPS_uvZitb69OSB', duration: '03:18' }
          ];
          let currentIdx = 0;
          let isPlaying = true;
          const playIcon = document.getElementById('playPauseIcon');

          function loadTrack(idx) {
            currentIdx = (idx + tracks.length) % tracks.length;
            const t = tracks[currentIdx];
            document.getElementById('playerTitle').textContent = t.title;
            document.getElementById('playerArtist').textContent = t.artist;
            document.getElementById('playerArt').src = t.art;
            document.getElementById('totalTime').textContent = t.duration;
            document.querySelectorAll('#trackList .rm-track-row').forEach((row, i) => {
              row.classList.toggle('is-playing', i === currentIdx);
            });
          }

          document.querySelectorAll('#trackList .rm-track-row').forEach((row) => {
            row.addEventListener('click', (e) => {
              if (e.target.closest('.fav-toggle')) return;
              loadTrack(Number(row.getAttribute('data-track')));
              isPlaying = true;
              playIcon.textContent = 'pause';
            });
          });

          document.getElementById('playPauseBtn').addEventListener('click', () => {
            isPlaying = !isPlaying;
            playIcon.textContent = isPlaying ? 'pause' : 'play_arrow';
          });
          document.getElementById('prevBtn').addEventListener('click', () => loadTrack(currentIdx - 1));
          document.getElementById('nextBtn').addEventListener('click', () => loadTrack(currentIdx + 1));

          document.querySelectorAll('.fav-toggle').forEach((btn) => {
            btn.addEventListener('click', () => {
              const icon = btn.querySelector('span');
              const active = icon.classList.toggle('icon-filled');
              icon.classList.toggle('rm-text-accent', active);
            });
          });

          // Comment Append
          document.getElementById('commentForm').addEventListener('submit', (e) => {
            e.preventDefault();
            const input = document.getElementById('commentInput');
            if (!input.value.trim()) return;
            const item = document.createElement('div');
            item.className = 'rm-card-subtle';
            item.classList.add('rm-comment-padding');
            item.innerHTML = '<div class="rm-between"><strong>شما</strong><span class="rm-hint">هم‌اکنون</span></div><div class="rm-comment-content"></div>';
            item.lastChild.textContent = input.value.trim();
            document.getElementById('commentList').appendChild(item);
            input.value = '';
          });

          // Admin Table Filter
          const adminSearch = document.getElementById('adminSearch');
          const adminRows = Array.from(document.querySelectorAll('#adminTable tbody tr'));
          adminSearch.addEventListener('input', () => {
            const q = adminSearch.value.toLowerCase();
            let visible = 0;
            adminRows.forEach((tr) => {
              const match = tr.textContent.toLowerCase().includes(q);
              tr.hidden = !match;
              if (match) visible++;
            });
            document.getElementById('adminCount').textContent = 'نمایش ' + visible + ' از ' + adminRows.length + ' انتشار';
          });

          // Responsive Viewport Switcher
          const vpStage = document.getElementById('vpStage');
          const vpReadout = document.getElementById('vpReadout');
          const vpLabels = {
            desktop: 'فعال: دسکتاپ · نوار کناری باز',
            tablet: 'فعال: تبلت · ناوبری فشرده',
            mobile: 'فعال: موبایل · ناوبری پایین و مینی‌پلیر'
          };
          document.querySelectorAll('#viewportSwitcher .rm-seg-btn').forEach((btn) => {
            btn.addEventListener('click', () => {
              const vp = btn.getAttribute('data-vp');
              document.querySelectorAll('#viewportSwitcher .rm-seg-btn').forEach((b) => b.classList.remove('is-selected'));
              btn.classList.add('is-selected');
              vpStage.className = 'rm-viewport-stage is-' + vp;
              vpReadout.textContent = vpLabels[vp];
            });
          });
        })();
}

// Genre form preview controls. Initialize only when the matching markup is present.
if (
    document.getElementById('createModeBtn') &&
    document.getElementById('crumbMode') &&
    document.getElementById('editModeBtn') &&
    document.getElementById('genreDesc') &&
    document.getElementById('genreForm') &&
    document.getElementById('genreName') &&
    document.getElementById('genreSlug') &&
    document.getElementById('nameErr') &&
    document.getElementById('pageHeading') &&
    document.getElementById('saveMsg') &&
    document.getElementById('submitBtn') &&
    document.getElementById('genreForm').method.toLowerCase() !== 'post'
) {
    // UI behavior from _12/code.html
    (function () {
    const nameInp = document.getElementById('genreName');
          const slugInp = document.getElementById('genreSlug');
          const editBtn = document.getElementById('editModeBtn');
          const createBtn = document.getElementById('createModeBtn');

          editBtn.addEventListener('click', () => {
            editBtn.classList.add('is-active'); createBtn.classList.remove('is-active');
            document.getElementById('pageHeading').textContent = 'ویرایش سبک موسیقی';
            document.getElementById('crumbMode').textContent = 'ویرایش سبک';
            document.getElementById('submitBtn').textContent = 'ذخیره تغییرات';
            nameInp.value = 'الکترونیک'; slugInp.value = 'electronic';
            document.getElementById('genreDesc').value = 'ریتم‌های سینت‌سایزر، بافت‌های گرم آنالوگ و تنظیم‌های مدرن الکترونیک.';
          });
          createBtn.addEventListener('click', () => {
            createBtn.classList.add('is-active'); editBtn.classList.remove('is-active');
            document.getElementById('pageHeading').textContent = 'افزودن سبک موسیقی';
            document.getElementById('crumbMode').textContent = 'افزودن سبک';
            document.getElementById('submitBtn').textContent = 'ثبت سبک';
            nameInp.value = ''; slugInp.value = ''; document.getElementById('genreDesc').value = '';
          });

          document.getElementById('genreForm').addEventListener('submit', (e) => {
            e.preventDefault();
            if (!nameInp.value.trim()) { document.getElementById('nameErr').hidden = false; }
            else {
              document.getElementById('nameErr').hidden = true;
              const msg = document.getElementById('saveMsg');
              msg.textContent = 'سبک موسیقی ذخیره شد.';
              msg.classList.add('rm-text-success');
            }
          });
        })();
}

// Genre filtering and deletion preview. Initialize only when the matching markup is present.
if (
    document.getElementById('cancelDeleteBtn') &&
    document.getElementById('clearSearchBtn') &&
    document.getElementById('confirmDeleteBtn') &&
    document.getElementById('deleteModal') &&
    document.getElementById('deleteModalMsg') &&
    document.getElementById('emptyState') &&
    document.getElementById('genreCountBadge') &&
    document.getElementById('searchInput') &&
    document.getElementById('tableCard') &&
    document.getElementById('toast') &&
    document.getElementById('toastText')
) {
    // UI behavior from _2/code.html
    (function () {
    const toFa = n => String(n).replace(/\d/g, d => '۰۱۲۳۴۵۶۷۸۹'[d]);
          const searchInput = document.getElementById('searchInput');
          function filterRows() {
            const q = searchInput.value.trim().toLowerCase();
            let visible = 0;
            document.querySelectorAll('#genresTbody tr').forEach(tr => {
              const ok = !q || tr.dataset.name.toLowerCase().includes(q);
              tr.hidden = !ok;
              if (ok) visible++;
            });
            document.getElementById('genreCountBadge').textContent = toFa(visible) + ' سبک';
            document.getElementById('tableCard').hidden = visible === 0;
            document.getElementById('emptyState').hidden = visible > 0;
          }
          searchInput.addEventListener('input', filterRows);
          document.getElementById('clearSearchBtn').addEventListener('click', () => { searchInput.value = ''; filterRows(); });

          const modal = document.getElementById('deleteModal');
          let pendingName = '';
          document.querySelectorAll('.js-delete').forEach(btn => {
            btn.addEventListener('click', () => {
              pendingName = btn.dataset.name;
              document.getElementById('deleteModalMsg').textContent = 'حذف سبک «' + pendingName + '» پیوند آن را از ' + btn.dataset.count + ' آهنگ مجموعه برمی‌دارد.';
              modal.hidden = false;
            });
          });
          document.getElementById('cancelDeleteBtn').addEventListener('click', () => { modal.hidden = true; });
          document.getElementById('confirmDeleteBtn').addEventListener('click', () => {
            modal.hidden = true;
            document.getElementById('toastText').textContent = 'سبک «' + pendingName + '» از پیش‌نمایش حذف شد.';
            const t = document.getElementById('toast');
            t.hidden = false;
            setTimeout(() => { t.hidden = true; }, 3000);
          });
        })();
}

// Song playback preview controls. Initialize only when the matching markup is present.
if (
    document.getElementById('playBtn') &&
    document.getElementById('playIcon')
) {
    // UI behavior from _11/code.html
    (function () {
    document.getElementById('playBtn').addEventListener('click', () => {
            const ic = document.getElementById('playIcon');
            ic.textContent = ic.textContent === 'play_arrow' ? 'pause' : 'play_arrow';
          });
        })();
}

// Song form preview controls. Initialize only when the matching markup is present.
if (
    document.getElementById('createBtn') &&
    document.getElementById('crumbMode') &&
    document.getElementById('editBtn') &&
    document.getElementById('pageHeading') &&
    document.getElementById('sTitle') &&
    document.getElementById('saveMsg') &&
    document.getElementById('songForm') &&
    document.getElementById('submitBtn') &&
    document.getElementById('titleErr') &&
    document.getElementById('songForm').method.toLowerCase() !== 'post'
) {
    // UI behavior from _9/code.html
    (function () {
    const eBtn = document.getElementById('editBtn'), cBtn = document.getElementById('createBtn');
          eBtn.addEventListener('click', () => { eBtn.classList.add('is-active'); cBtn.classList.remove('is-active'); document.getElementById('pageHeading').textContent = 'ویرایش آهنگ'; document.getElementById('crumbMode').textContent = 'ویرایش آهنگ'; document.getElementById('submitBtn').textContent = 'ذخیره تغییرات'; document.getElementById('sTitle').value = 'شب‌های تهران'; });
          cBtn.addEventListener('click', () => { cBtn.classList.add('is-active'); eBtn.classList.remove('is-active'); document.getElementById('pageHeading').textContent = 'افزودن آهنگ'; document.getElementById('crumbMode').textContent = 'افزودن آهنگ'; document.getElementById('submitBtn').textContent = 'ذخیره'; document.getElementById('sTitle').value = ''; });
          document.getElementById('songForm').addEventListener('submit', e => {
            e.preventDefault();
            if (!document.getElementById('sTitle').value.trim()) { document.getElementById('titleErr').hidden = false; }
            else { document.getElementById('titleErr').hidden = true; document.getElementById('saveMsg').textContent = 'تغییرات با موفقیت ذخیره شد.'; document.getElementById('saveMsg').classList.add('rm-text-success'); }
          });
        })();
}

// Song filtering and deletion preview. Initialize only when the matching markup is present.
if (
    document.getElementById('cancelDeleteBtn') &&
    document.getElementById('clearFiltersBtn') &&
    document.getElementById('confirmDeleteBtn') &&
    document.getElementById('deleteModal') &&
    document.getElementById('deleteTargetName') &&
    document.getElementById('emptyState') &&
    document.getElementById('genreFilter') &&
    document.getElementById('searchInput') &&
    document.getElementById('songCountBadge') &&
    document.getElementById('tableCard') &&
    document.getElementById('toast')
) {
    // UI behavior from _7/code.html
    (function () {
    const faNum = n => String(n).replace(/\d/g, d => '۰۱۲۳۴۵۶۷۸۹'[d]);
          function filterRows() {
            const q = document.getElementById('searchInput').value.trim().toLowerCase();
            const g = document.getElementById('genreFilter').value;
            let vis = 0;
            document.querySelectorAll('#songsTbody tr').forEach(tr => {
              const ok = (!q || tr.dataset.title.toLowerCase().includes(q) || tr.dataset.artist.toLowerCase().includes(q)) && (!g || tr.dataset.genre === g);
              tr.hidden = !ok; if (ok) vis++;
            });
            document.getElementById('songCountBadge').textContent = faNum(vis) + ' آهنگ';
            document.getElementById('tableCard').hidden = vis === 0;
            document.getElementById('emptyState').hidden = vis > 0;
          }
          document.getElementById('searchInput').addEventListener('input', filterRows);
          document.getElementById('genreFilter').addEventListener('change', filterRows);
          document.getElementById('clearFiltersBtn').addEventListener('click', () => { document.getElementById('searchInput').value = ''; document.getElementById('genreFilter').value = ''; filterRows(); });
          document.querySelectorAll('.js-play').forEach(b => b.addEventListener('click', () => { const i = b.querySelector('.material-symbols-outlined'); i.textContent = i.textContent === 'play_arrow' ? 'pause' : 'play_arrow'; }));
          const modal = document.getElementById('deleteModal');
          document.querySelectorAll('.js-delete').forEach(b => b.addEventListener('click', () => { document.getElementById('deleteTargetName').textContent = b.dataset.name; modal.hidden = false; }));
          document.getElementById('cancelDeleteBtn').addEventListener('click', () => { modal.hidden = true; });
          document.getElementById('confirmDeleteBtn').addEventListener('click', () => { modal.hidden = true; const t = document.getElementById('toast'); t.hidden = false; setTimeout(() => { t.hidden = true; }, 2800); });
        })();
}
