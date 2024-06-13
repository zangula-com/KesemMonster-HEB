(function(i,s,o,g,r,a,m){i['GoogleAnalyticsObject']=r;i[r]=i[r]||function(){
(i[r].q=i[r].q||[]).push(arguments)},i[r].l=1*new Date();a=s.createElement(o),
m=s.getElementsByTagName(o)[0];a.async=1;a.src=g;m.parentNode.insertBefore(a,m)
})(window,document,'script','https://www.google-analytics.com/analytics.js','ga');

ga('create', 'UA-71641613-37', 'auto');
ga('set', 'page', 'index.html');
ga('send', 'pageview');

function GATreckScreen(page)
{
	ga('set', 'page', page);
	ga('send', 'pageview');
}

function GATreckEvent(category, action)
{
	ga('send', 'event', category, action, '');
}

<!-- End Google Analytics -->

/*
var _gaq = _gaq || [];
_gaq.push(['_setAccount', 'UA-71641613-37']);
_gaq.push(['_trackPageview', "index.html"]);
(
	function() {
		var ga = document.createElement('script');
		ga.type = 'text/javascript';
		ga.async = true;
		ga.src = ('https:' == document.location.protocol ? 'https://ssl' : 'http://www') + '.google-analytics.com/ga.js';
		var s = document.getElementsByTagName('script')[0];
		s.parentNode.insertBefore(ga, s);
	}
)();
function GATreckScreen(page)
{
	_gaq.push(['_trackPageview', page]);
}
function GATreckEvent(category, action)
{
	_gaq.push(['_trackEvent', category, action]);
}

*/
