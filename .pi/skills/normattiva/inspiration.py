# Inspiration File: Example usage pattern for Normattiva tools

'''
Normattiva (www.normattiva.it) is teh semi-official website where you can find original and udated italian laws.
Example of URL: "https://www.normattiva.it/uri-res/N2Ls?urn:nir:stato:legge:2022;53").

For search_law it needs an API key for exa.ai.
'''

from typing import Annotated

class NormattivaTools:
    """
    This class follows the pattern required for local project skills.
    It provides methods to interact with Normattiva.it.
    """

    def __init__(self, exa_api_key: str = None):
        self.exa_api_key = exa_api_key

    def get_law_markdown(self, url: str) -> str:
        """Fetch and convert Italian law to Markdown from a given URL."""
        print(f"Fetching law from: {url}")
        # Implementation would involve requests + BeautifulSoup + html2text
        return f"# Law Content\nFetched from {url}"
    
    def unencode_urn_nri_url(self, url: str) -> str:
        """Correct the URN:NRI URL because encoded does not work."""
        if ("N2Ls?urn:nir" in url or "N2Ls?urn%3Anir" in url):
            # Replace common encodings back to their literal characters
            url = url.replace("%3A", ":").replace("%3B", ";").replace("%21", "!")
        return url

    def search(self, query: str) -> list:
        """Search laws using Exa AI restricted to normattiva.it domain."""
        print(f"Searching for: {query} on normattiva.it")
        # Logic: Use Exa API with 'site:normattiva.it' filter
        # Then apply unencode_urn_nri_url to results
        return [] # Returns list of cleaned URLs
