// PALIST site interactions - script.js

document.addEventListener('DOMContentLoaded', function(){
  // Mobile menu toggle (header)
  var mobileToggles = document.querySelectorAll('#mobile-menu-toggle');
  mobileToggles.forEach(function(btn){
    btn.addEventListener('click', function(){
      var sidebar = document.querySelector('.sidebar');
      var nav = document.querySelector('.nav');
      if(sidebar){
        sidebar.classList.toggle('open');
      }
      if(nav){
        nav.classList.toggle('open');
        nav.style.display = nav.style.display === 'flex' ? 'none' : 'flex';
      }
    });
  });

  // Insert current year in footer
  var y = new Date().getFullYear();
  var yearEl = document.getElementById('year');
  if(yearEl) yearEl.textContent = y;

  // Opportunities search & filter
  var searchInput = document.getElementById('search-input');
  var filterSelect = document.getElementById('filter-select');
  var oppsList = document.getElementById('opps-list');
  function filterOpps(){
    if(!oppsList) return;
    var q = searchInput ? searchInput.value.toLowerCase() : '';
    var type = filterSelect ? filterSelect.value : '';
    var cards = oppsList.querySelectorAll('.opp');
    cards.forEach(function(card){
      var text = card.textContent.toLowerCase();
      var tags = card.getAttribute('data-tags') || '';
      var matchQ = q === '' || text.indexOf(q) !== -1;
      var matchType = type === '' || tags.indexOf(type) !== -1;
      card.style.display = (matchQ && matchType) ? '' : 'none';
    });
  }
  if(searchInput) searchInput.addEventListener('input', filterOpps);
  if(filterSelect) filterSelect.addEventListener('change', filterOpps);

  // Simple contact form handler (no backend) — show confirmation
  var contactForm = document.getElementById('contact-form');
  if(contactForm){
    contactForm.addEventListener('submit', function(e){
      e.preventDefault();
      var name = contactForm.elements['name'].value || 'Friend';
      alert('Thanks, ' + name + '! Your message has been received (demo).');
      contactForm.reset();
    });
  }

  // Language switcher: set html lang and dir, persist in localStorage
  var langBtns = document.querySelectorAll('.lang-btn');

  // Translations object (keeps content out of HTML)
  var translations = {
    en: {
      "nav.home": "Home",
      "nav.about": "About",
      "nav.opportunities": "Opportunities",
      "nav.events": "Events",
      "nav.dashboard": "Dashboard",
      "nav.contact": "Contact",

      /* page titles */
      "title.home": "PALIST — Home",
      "title.about": "PALIST — About",
      "title.opportunities": "PALIST — Opportunities",
      "title.events": "PALIST — Events",
      "title.contact": "PALIST — Contact",

      /* hero */
      "hero.title": "Empowering Palestine's IT Professionals",
      "hero.lead": "PALIST supports graduates and professionals with jobs, training, events, and community initiatives to grow Palestine's digital future.",
      "hero.cta.find": "Find Opportunities",
      "hero.cta.learn": "Learn More",
      "hero.stats.members.value": "1,200+",
      "hero.stats.members.label": "Members",
      "hero.stats.jobs.value": "350+",
      "hero.stats.jobs.label": "Jobs posted",
      "hero.stats.events.value": "120+",
      "hero.stats.events.label": "Events held",
      "hero.visual": "Visual Element",

      /* auth */
      "auth.login": "Login",
      "auth.join": "Join PALIST",
      "auth.logout": "Logout",

      /* services */
      "services.jobs.title": "Jobs",
      "services.jobs.desc": "Find curated job opportunities from trusted employers.",
      "services.trainings.title": "Trainings",
      "services.trainings.desc": "Upskill through workshops and certified courses.",
      "services.events.title": "Events",
      "services.events.desc": "Attend meetups, hackathons and industry talks.",
      "services.workshops.title": "Workshops",
      "services.workshops.desc": "Hands-on sessions with industry mentors.",

      /* featured */
      "featured.title": "Featured Opportunities",
      "featured.1.title": "Frontend Developer",
      "featured.1.meta": "Full-time • On-site • Ramallah",
      "featured.1.desc": "Work on modern web apps with a friendly engineering team. Competitive salary and benefits.",
      "featured.2.title": "Data Analyst (Remote)",
      "featured.2.meta": "Part-time • Remote",
      "featured.2.desc": "Analyze datasets and build dashboards to support decision making across teams.",
      "featured.3.title": "Cloud Engineer Internship",
      "featured.3.meta": "Internship • On-site • Gaza",
      "featured.3.desc": "3-month paid internship focused on cloud infrastructure and automation.",

      /* impact */
      "impact.title": "Community Impact",
      "impact.trained.value": "500+",
      "impact.trained.label": "Trained graduates",
      "impact.employers.value": "200+",
      "impact.employers.label": "Employers engaged",
      "impact.volunteers.value": "80+",
      "impact.volunteers.label": "Active volunteers",
      "impact.members.value": "1,000+",
      "impact.members.label": "Community members",

      /* cta */
      "cta.title": "Join PALIST and advance your IT career",
      "cta.lead": "Connect with employers, access trainings, and be part of a growing professional community.",
      "cta.join": "Become a member",

      /* about preview */
      "about.preview.title": "What is PALIST?",
      "about.preview.lead": "PALIST represents and supports IT graduates and professionals across Palestine. We provide career resources, advocacy, and training to boost employability and digital skills.",
      "about.preview.cta": "Read our story",

      /* opportunities */
      "opps.title": "Opportunities",
      "opps.search": "Search roles, companies, locations",
      "opps.filter.all": "All types",
      "tags.fulltime": "Full-time",
      "tags.parttime": "Part-time",
      "tags.internship": "Internship",
      "tags.remote": "Remote",
      "tags.training": "Training",

      /* events */
      "events.title": "Upcoming Events",
      "events.1.date": "May 20, 2026",
      "events.1.title": "Career Fair",
      "events.1.meta": "Ramallah — In-person",
      "events.1.desc": "Meet top employers and discover open roles in the tech sector.",
      "events.2.date": "June 5, 2026",
      "events.2.title": "Frontend Workshop",
      "events.2.meta": "Online — Free",
      "events.2.desc": "Hands-on workshop on modern frontend development techniques.",

      /* contact */
      "contact.info.title": "Contact Information",
      "contact.info.lead": "Reach out to PALIST for partnerships, events or support.",
      "contact.info.email.label": "Email:",
      "contact.info.phone.label": "Phone:",
      "contact.info.address.label": "Address:",
      "contact.form.title": "Send us a message",
      "contact.form.name": "Name",
      "contact.form.email": "Email",
      "contact.form.message": "Message",
      "contact.form.send": "Send Message",
      "contact.form.reset": "Reset",

      /* contact page HTML snippets */
      "contact.info.email": "<strong>Email:</strong> info@palist.ps",
      "contact.info.phone": "<strong>Phone:</strong> +970 59 000 0000",
      "contact.info.address": "<strong>Address:</strong> Ramallah, Palestine",

      /* footer */
      "brand.name": "PALIST",
      "footer.tagline": "Supporting Palestine's IT talent through jobs, training and advocacy.",
      "footer.links.title": "Quick links",
      "footer.services.title": "Services",
      "footer.services.jobboard": "Job board",
      "footer.services.trainings": "Trainings",
      "footer.services.workshops": "Workshops",
      "footer.contact": "Contact",
      "footer.contact.info": "info@palist.ps<br>+970 59 000 0000",
      "footer.copyright": "© {year} PALIST. All rights reserved.",

      /* dashboard */
      "dashboard.title": "PALIST — Dashboard",
      "dashboard.overview": "Overview",
      "dashboard.profile": "Profile",
      "dashboard.settings": "Settings",

      /* language button labels */
      "lang.en": "EN",
        "lang.ar": "Arabic",

        /* about page */
        "about.title": "About PALIST",
        "about.lead": "PALIST connects graduates and professionals with jobs, training and community programs.",
        "about.mission.title": "Our mission",
        "about.mission.missionTitle": "Mission",
        "about.mission.missionDesc": "Support IT talent with career resources, advocacy and training.",
        "about.mission.visionTitle": "Vision",
        "about.mission.visionDesc": "A thriving Palestinian digital economy where local talent thrives.",
        "about.who.title": "Who we serve",
        "about.who.graduates.title": "Graduates",
        "about.who.graduates.desc": "Recent graduates seeking entry-level roles and mentorship.",
        "about.who.professionals.title": "Professionals",
        "about.who.professionals.desc": "Experienced practitioners looking for career growth and networks.",
        "about.who.employers.title": "Employers",
        "about.who.employers.desc": "Companies and organizations hiring or partnering with PALIST.",
        "about.values.title": "Our values",
        "about.values.integrity.title": "Integrity",
        "about.values.integrity.desc": "We act with honesty and responsibility.",
        "about.values.inclusion.title": "Inclusion",
        "about.values.inclusion.desc": "We welcome diverse voices and backgrounds.",
        "about.values.excellence.title": "Excellence",
        "about.values.excellence.desc": "We strive for high quality in programs and services.",
        "about.story.title": "Our story",
        "about.story.2015.year": "2015",
        "about.story.2015.desc": "PALIST was founded to support IT graduates.",
        "about.story.2018.year": "2018",
        "about.story.2018.desc": "Expanded programs to include trainings and events.",
        "about.story.2022.year": "2022",
        "about.story.2022.desc": "Launched partnerships with employers and communities.",
        "about.cta.title": "Get involved",
        "about.cta.lead": "Partner with us, volunteer, or join PALIST to grow your career.",
        "about.cta.contact": "Contact us",

        /* opportunities specific */
        "opps.1.title": "Frontend Developer",
        "opps.1.meta": "Full-time • Ramallah",
        "opps.1.desc": "Build responsive web applications with modern tooling.",
        "opps.2.title": "UI/UX Designer",
        "opps.2.meta": "Part-time • Remote",
        "opps.2.desc": "Design intuitive interfaces and improve user journeys.",
        "opps.3.title": "DevOps Intern",
        "opps.3.meta": "Internship • Gaza",
        "opps.3.desc": "Learn cloud automation and CI/CD with mentors.",
        "opps.apply": "Apply now",

        /* dashboard */
        "dashboard.stats.activeApps": "Total Opportunities",
        "dashboard.stats.upcomingEvents": "Upcoming Events",
        "dashboard.stats.savedJobs": "Saved Applications",
        "dashboard.recentOpportunities": "Recent Opportunities",
        "dashboard.recent.1.title": "Mobile Developer",
        "dashboard.recent.1.meta": "Full-time",
        "dashboard.recent.2.title": "QA Engineer",
        "dashboard.recent.2.meta": "Part-time",
        "dashboard.view": "View",

        /* contact extras */
        "contact.map.title": "Our location",
        "contact.map.placeholder": "Map placeholder"
        ,
        /* small missing keys */
        "events.register": "Register",
        "opps.filter": "Filter opportunities"
    },
    ar: {
      "nav.home": "الرئيسية",
      "nav.about": "من نحن",
      "nav.opportunities": "الفرص",
      "nav.events": "الفعاليات",
      "nav.dashboard": "لوحة التحكم",
      "nav.contact": "تواصل",

      /* page titles */
      "title.home": "PALIST — الرئيسية",
      "title.about": "PALIST — من نحن",
      "title.opportunities": "PALIST — الفرص",
      "title.events": "PALIST — الفعاليات",
      "title.contact": "PALIST — تواصل",

      /* hero */
      "hero.title": "تمكين محترفي تكنولوجيا المعلومات في فلسطين",
      "hero.lead": "يمد PALIST الخريجين والمحترفين بفرص عمل وتدريب وفعاليات ومبادرات مجتمعية لتنمية مستقبل رقمي قوي.",
      "hero.cta.find": "ابحث عن فرص",
      "hero.cta.learn": "المزيد",
      "hero.stats.members.value": "1,200+",
      "hero.stats.members.label": "أعضاء",
      "hero.stats.jobs.value": "350+",
      "hero.stats.jobs.label": "وظائف منشورة",
      "hero.stats.events.value": "120+",
      "hero.stats.events.label": "فعاليات",
      "hero.visual": "عنصر مرئي",

      /* auth */
      "auth.login": "تسجيل الدخول",
      "auth.join": "انضم إلى PALIST",
      "auth.logout": "تسجيل الخروج",

      /* services */
      "services.jobs.title": "الوظائف",
      "services.jobs.desc": "اعثر على فرص عمل مختارة من أصحاب عمل موثوقين.",
      "services.trainings.title": "التدريب",
      "services.trainings.desc": "طور مهاراتك من خلال ورش عمل ودورات معتمدة.",
      "services.events.title": "الفعاليات",
      "services.events.desc": "احضر لقاءات ومسابقات ومحاضرات صناعية.",
      "services.workshops.title": "ورش العمل",
      "services.workshops.desc": "جلسات تطبيقية مع مرشدين من القطاع.",

      /* featured */
      "featured.title": "الفرص المميزة",
      "featured.1.title": "مطور واجهات أمامية",
      "featured.1.meta": "دوام كامل • متواجد • رام الله",
      "featured.1.desc": "عمل على تطبيقات ويب حديثة مع فريق هندسي ودود. راتب ومزايا تنافسية.",
      "featured.2.title": "محلل بيانات (عن بعد)",
      "featured.2.meta": "دوام جزئي • عن بعد",
      "featured.2.desc": "حلل مجموعات البيانات وأنشئ لوحات معلومات لدعم اتخاذ القرار.",
      "featured.3.title": "تدريب مهندس سحابة",
      "featured.3.meta": "تدريب • متواجد • غزة",
      "featured.3.desc": "تدريب مدفوع لمدة 3 أشهر يركز على البنية التحتية السحابية والأتمتة.",

      /* impact */
      "impact.title": "تأثير المجتمع",
      "impact.trained.value": "500+",
      "impact.trained.label": "خريجون مدرَّبون",
      "impact.employers.value": "200+",
      "impact.employers.label": "أصحاب عمل مشاركون",
      "impact.volunteers.value": "80+",
      "impact.volunteers.label": "متطوعون نشطون",
      "impact.members.value": "1,000+",
      "impact.members.label": "أعضاء المجتمع",

      /* cta */
      "cta.title": "انضم إلى PALIST وطور مسيرتك المهنية في تكنولوجيا المعلومات",
      "cta.lead": "تواصل مع أصحاب العمل، واستفد من التدريبات، وكن جزءًا من مجتمع مهني متنامٍ.",
      "cta.join": "كن عضواً",

      /* about preview */
      "about.preview.title": "ما هي PALIST؟",
      "about.preview.lead": "تمثل PALIST وتدعم خريجي ومختصي تكنولوجيا المعلومات في فلسطين. نقدم موارد مهنية ودورات لتعزيز التوظيف والمهارات الرقمية.",
      "about.preview.cta": "اقرأ قصتنا",

      /* opportunities */
      "opps.title": "الفرص",
      "opps.search": "ابحث عن الأدوار، الشركات، المواقع",
      "opps.filter.all": "كل الأنواع",
      "tags.fulltime": "دوام كامل",
      "tags.parttime": "دوام جزئي",
      "tags.internship": "تدريب",
      "tags.remote": "عن بعد",
      "tags.training": "تدريب",

      /* events */
      "events.title": "الفعاليات القادمة",
      "events.1.date": "20 مايو 2026",
      "events.1.title": "معرض الوظائف",
      "events.1.meta": "رام الله — حضورياً",
      "events.1.desc": "التقِ بأصحاب العمل واكتشف الفرص المفتوحة في القطاع.",
      "events.2.date": "5 يونيو 2026",
      "events.2.title": "ورشة عمل الواجهة الأمامية",
      "events.2.meta": "عبر الإنترنت — مجاني",
      "events.2.desc": "ورشة تطبيقية حول تقنيات الواجهة الأمامية الحديثة.",

      /* contact */
      "contact.info.title": "معلومات الاتصال",
      "contact.info.lead": "تواصل مع PALIST للشراكات والفعاليات أو الدعم.",
      "contact.info.email.label": "البريد الإلكتروني:",
      "contact.info.phone.label": "الهاتف:",
      "contact.info.address.label": "العنوان:",
      "contact.form.title": "أرسل لنا رسالة",
      "contact.form.name": "الاسم",
      "contact.form.email": "البريد الإلكتروني",
      "contact.form.message": "الرسالة",
      "contact.form.send": "إرسال الرسالة",
      "contact.form.reset": "إعادة تعيين",

      /* contact page HTML snippets */
      "contact.info.email": "<strong>البريد الإلكتروني:</strong> info@palist.ps",
      "contact.info.phone": "<strong>الهاتف:</strong> +970 59 000 0000",
      "contact.info.address": "<strong>العنوان:</strong> رام الله، فلسطين",

      /* footer */
      "brand.name": "PALIST",
      "footer.tagline": "دعم مواهب تكنولوجيا المعلومات في فلسطين من خلال الوظائف والتدريب والدعوة.",
      "footer.links.title": "روابط سريعة",
      "footer.services.title": "الخدمات",
      "footer.services.jobboard": "لوحة الوظائف",
      "footer.services.trainings": "التدريبات",
      "footer.services.workshops": "ورش العمل",
      "footer.contact": "تواصل",
      "footer.contact.info": "info@palist.ps<br>+970 59 000 0000",
      "footer.copyright": "© {year} PALIST. جميع الحقوق محفوظة.",

      /* dashboard */
      "dashboard.title": "لوحة تحكم PALIST",
      "dashboard.overview": "نظرة عامة",
      "dashboard.profile": "الملف الشخصي",
      "dashboard.settings": "الإعدادات",

      /* language button labels */
      "lang.en": "EN",
      "lang.ar": "العربية",

      /* about page */
      "about.title": "عن PALIST",
      "about.lead": "يربط PALIST الخريجين والمحترفين بالوظائف والتدريب والبرامج المجتمعية.",
      "about.mission.title": "مهمتنا",
      "about.mission.missionTitle": "المهمة",
      "about.mission.missionDesc": "دعم مواهب تكنولوجيا المعلومات بموارد مهنية ودورات وتدريب.",
      "about.mission.visionTitle": "الرؤية",
      "about.mission.visionDesc": "اقتصاد رقمي فلسطيني مزدهر يتيح لمواهبنا النجاح.",
      "about.who.title": "من نخدم",
      "about.who.graduates.title": "الخريجون",
      "about.who.graduates.desc": "خريجون حديثون يبحثون عن فرص وموجهين.",
      "about.who.professionals.title": "المحترفون",
      "about.who.professionals.desc": "ممارسون ذوو خبرة يسعون للنمو المهني.",
      "about.who.employers.title": "أصحاب العمل",
      "about.who.employers.desc": "شركات ومنظمات توظف أو تتعاون مع PALIST.",
      "about.values.title": "قيمنا",
      "about.values.integrity.title": "النزاهة",
      "about.values.integrity.desc": "نلتزم بالصدق والمسؤولية.",
      "about.values.inclusion.title": "الشمول",
      "about.values.inclusion.desc": "نرحب بالأصوات والخلفيات المختلفة.",
      "about.values.excellence.title": "التميز",
      "about.values.excellence.desc": "نسعى لجودة عالية في البرامج والخدمات.",
      "about.story.title": "قصتنا",
      "about.story.2015.year": "2015",
      "about.story.2015.desc": "تأسس PALIST لدعم خريجي تكنولوجيا المعلومات.",
      "about.story.2018.year": "2018",
      "about.story.2018.desc": "قمنا بتوسيع البرامج لتشمل التدريب والفعاليات.",
      "about.story.2022.year": "2022",
      "about.story.2022.desc": "أطلقنا شراكات مع أصحاب العمل والمجتمعات.",
      "about.cta.title": "شارك معنا",
      "about.cta.lead": "تعاون معنا أو تطوع أو انضم إلى PALIST لتطوير مسيرتك.",
      "about.cta.contact": "تواصل معنا",

      /* opportunities specific */
      "opps.1.title": "مطور واجهات أمامية",
      "opps.1.meta": "دوام كامل • رام الله",
      "opps.1.desc": "بناء تطبيقات ويب متجاوبة بأحدث الأدوات.",
      "opps.2.title": "مصمم واجهات وتجربة المستخدم",
      "opps.2.meta": "دوام جزئي • عن بعد",
      "opps.2.desc": "تصميم واجهات سهلة وتحسين تجربة المستخدم.",
      "opps.3.title": "متدرب DevOps",
      "opps.3.meta": "تدريب • غزة",
      "opps.3.desc": "تعلم أتمتة السحابة وCI/CD مع مرشدين.",
      "opps.apply": "قدّم الآن",

      /* dashboard */
      "dashboard.stats.activeApps": "إجمالي الفرص",
      "dashboard.stats.upcomingEvents": "الفعاليات القادمة",
      "dashboard.stats.savedJobs": "الطلبات المحفوظة",
      "dashboard.recentOpportunities": "الفرص الأخيرة",
      "dashboard.recent.1.title": "مطور جوال",
      "dashboard.recent.1.meta": "دوام كامل",
      "dashboard.recent.2.title": "مهندس ضمان الجودة",
      "dashboard.recent.2.meta": "دوام جزئي",
      "dashboard.view": "عرض",

      /* contact extras */
      "contact.map.title": "موقعنا",
      "contact.map.placeholder": "عنصر نائب للخريطة"
      ,
      /* small missing keys */
      "events.register": "سجل الآن",
      "opps.filter": "تصفية الفرص"
    }
  };

  // capture original content so we can fallback when translations are missing
  function captureOriginals(){
    document.querySelectorAll('[data-i18n]').forEach(function(el){
      if(!el.hasAttribute('data-orig')) el.setAttribute('data-orig', (el.innerText || '').trim());
    });
    document.querySelectorAll('[data-i18n-html]').forEach(function(el){
      if(!el.hasAttribute('data-orig-html')) el.setAttribute('data-orig-html', (el.innerHTML || '').trim());
    });
    document.querySelectorAll('[data-i18n-placeholder]').forEach(function(el){
      if(!el.hasAttribute('data-orig-placeholder')) el.setAttribute('data-orig-placeholder', (el.getAttribute('placeholder') || '').trim());
    });
    // alt and aria fallbacks
    document.querySelectorAll('[data-i18n-alt]').forEach(function(el){
      if(!el.hasAttribute('data-orig-alt')) el.setAttribute('data-orig-alt', (el.getAttribute('alt') || '').trim());
    });
    document.querySelectorAll('[data-i18n-aria]').forEach(function(el){
      if(!el.hasAttribute('data-orig-aria')) el.setAttribute('data-orig-aria', (el.getAttribute('aria-label') || '').trim());
    });
  }

  // helper to replace tokens like {year}
  function replaceTokens(str){
    if(!str) return '';
    var y = new Date().getFullYear();
    return str.replace(/\{year\}/g, y);
  }

  // setLanguage: apply translations to elements with data-i18n and placeholders
  function setLanguage(lang){
    // ensure we have original text captured for fallbacks
    captureOriginals();
    var html = document.documentElement;
    if(lang === 'ar'){
      html.lang = 'ar'; html.dir = 'rtl';
      // Arabic-friendly font
      document.body.style.fontFamily = "'Tajawal', 'Noto Naskh Arabic', sans-serif";
    } else {
      html.lang = 'en'; html.dir = 'ltr';
      document.body.style.fontFamily = "'Inter', system-ui, -apple-system, 'Segoe UI', Roboto, Arial";
    }

    // translate text nodes
    var nodes = document.querySelectorAll('[data-i18n]');
    nodes.forEach(function(el){
      var key = el.getAttribute('data-i18n');
      var txt = (translations[lang] && translations[lang][key]);
      if(typeof txt === 'undefined' || txt === null || txt === ''){
        // fallback to original content if available
        var orig = el.getAttribute('data-orig') || el.innerText || '';
        if(!orig) console.warn('Missing translation key:', key, 'for language:', lang);
        el.innerText = orig;
      } else {
        el.innerText = txt;
      }
      // if this is a language button, also set an accessible label
      if(el.classList && el.classList.contains('lang-btn')){
        try{ el.setAttribute('aria-label', el.innerText); }catch(e){}
      }
      // for inputs/selects, also handle placeholder via data-i18n-placeholder
    });

    // translate HTML content nodes (allow limited markup like <br>)
    var htmlNodes = document.querySelectorAll('[data-i18n-html]');
    htmlNodes.forEach(function(el){
      var key = el.getAttribute('data-i18n-html');
      var txt = (translations[lang] && translations[lang][key]);
      if(typeof txt === 'undefined' || txt === null || txt === ''){
        var orig = el.getAttribute('data-orig-html') || el.innerHTML || '';
        if(!orig) console.warn('Missing HTML translation key:', key, 'for language:', lang);
        el.innerHTML = orig;
      } else {
        el.innerHTML = replaceTokens(txt);
      }
    });

    // placeholders
    var placeholders = document.querySelectorAll('[data-i18n-placeholder]');
    placeholders.forEach(function(el){
      var key = el.getAttribute('data-i18n-placeholder');
      var txt = (translations[lang] && translations[lang][key]);
      if(typeof txt === 'undefined' || txt === null || txt === ''){
        var orig = el.getAttribute('data-orig-placeholder') || el.getAttribute('placeholder') || '';
        if(!orig) console.warn('Missing placeholder translation key:', key, 'for language:', lang);
        txt = orig;
      }
      if(el.tagName.toLowerCase() === 'input' || el.tagName.toLowerCase() === 'textarea'){
        el.placeholder = txt;
      } else if(el.tagName.toLowerCase() === 'select'){
        // first option is the 'all types' option
        var firstOpt = el.querySelector('option[data-i18n]');
        if(firstOpt){ firstOpt.innerText = txt; }
      }
    });

    // alt attributes
    var altNodes = document.querySelectorAll('[data-i18n-alt]');
    altNodes.forEach(function(el){
      var key = el.getAttribute('data-i18n-alt');
      var txt = (translations[lang] && translations[lang][key]);
      if(typeof txt === 'undefined' || txt === null || txt === ''){
        var orig = el.getAttribute('data-orig-alt') || el.getAttribute('alt') || '';
        if(!orig) console.warn('Missing alt translation key:', key, 'for language:', lang);
        txt = orig;
      }
      el.setAttribute('alt', txt);
    });

    // aria-label attributes
    var ariaNodes = document.querySelectorAll('[data-i18n-aria]');
    ariaNodes.forEach(function(el){
      var key = el.getAttribute('data-i18n-aria');
      var txt = (translations[lang] && translations[lang][key]);
      if(typeof txt === 'undefined' || txt === null || txt === ''){
        var orig = el.getAttribute('data-orig-aria') || el.getAttribute('aria-label') || '';
        if(!orig) console.warn('Missing aria translation key:', key, 'for language:', lang);
        txt = orig;
      }
      try{ el.setAttribute('aria-label', txt); }catch(e){}
    });

    // update attributes like title element
    var titleEl = document.querySelector('title[data-i18n]');
    if(titleEl){ titleEl.innerText = translations[lang][titleEl.getAttribute('data-i18n')] || ''; }

    // set any plain text nodes that need token replacement (e.g., copyright)
    var copyrightEl = document.querySelector('[data-i18n="footer.copyright"]');
    if(copyrightEl){
      var raw = (translations[lang] && translations[lang]["footer.copyright"]) || '';
      copyrightEl.innerText = replaceTokens(raw);
    }

    // update language button pressed states
    langBtns.forEach(function(b){
      var is = b.getAttribute('data-lang') === lang;
      b.setAttribute('aria-pressed', is ? 'true' : 'false');
    });

    try{ localStorage.setItem('palist_lang', lang); }catch(e){}
  }

  // wire up language buttons and initialize
  if(langBtns.length){
    langBtns.forEach(function(btn){
      btn.addEventListener('click', function(){
        var lang = btn.getAttribute('data-lang');
        setLanguage(lang);
      });
    });
    var stored = null;
    try{ stored = localStorage.getItem('palist_lang'); }catch(e){}
    if(stored) setLanguage(stored);
    else {
      var nav = navigator.language || navigator.userLanguage || 'en';
      setLanguage(nav.indexOf('ar') === 0 ? 'ar' : 'en');
    }
  }
});
