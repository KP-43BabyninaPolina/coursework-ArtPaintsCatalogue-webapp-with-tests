import { useState } from 'react';
import { BrandsSection } from './features/brands/BrandsSection';
import { PaintsSection } from './features/paints/PaintsSection';
import { PigmentsSection } from './features/pigments/PigmentsSection';

type ActiveTab = 'paints' | 'brands' | 'pigments';

/**
 * Root single-page application component with state-driven tab navigation.
 */
export function App() {
  const [activeTab, setActiveTab] = useState<ActiveTab>('paints');
  const [brandFilterForPaints, setBrandFilterForPaints] = useState<number | null>(null);
  const [pigmentFilterForPaints, setPigmentFilterForPaints] = useState<number | null>(null);

  const handleViewBrandPaints = (brandId: number) => {
    setBrandFilterForPaints(brandId);
    setPigmentFilterForPaints(null);
    setActiveTab('paints');
  };

  const handleViewPigmentPaints = (pigmentId: number) => {
    setBrandFilterForPaints(null);
    setPigmentFilterForPaints(pigmentId);
    setActiveTab('paints');
  };

  return (
      <div className="app-shell">
        <header className="app-header">
          <div className="header-content">
            <div>
              <h1>Art Paints Catalogue</h1>
              <p className="subtitle">React + TypeScript + Fetch API Client</p>
            </div>

            <nav className="tab-nav" aria-label="Catalogue sections">
              <button
                  type="button"
                  className={`tab-btn ${activeTab === 'paints' ? 'active' : ''}`}
                  data-testid="tab-paints"
                  aria-current={activeTab === 'paints' ? 'page' : undefined}
                  onClick={() => setActiveTab('paints')}
              >
                Paints
              </button>
              <button
                  type="button"
                  className={`tab-btn ${activeTab === 'brands' ? 'active' : ''}`}
                  data-testid="tab-brands"
                  aria-current={activeTab === 'brands' ? 'page' : undefined}
                  onClick={() => {
                    setBrandFilterForPaints(null);
                    setPigmentFilterForPaints(null);
                    setActiveTab('brands');
                  }}
              >
                Brands
              </button>
              <button
                  type="button"
                  className={`tab-btn ${activeTab === 'pigments' ? 'active' : ''}`}
                  data-testid="tab-pigments"
                  aria-current={activeTab === 'pigments' ? 'page' : undefined}
                  onClick={() => {
                    setBrandFilterForPaints(null);
                    setPigmentFilterForPaints(null);
                    setActiveTab('pigments');
                  }}
              >
                Pigments
              </button>
            </nav>
          </div>
        </header>

        <main className="main-content">
          {activeTab === 'paints' ? (
              <PaintsSection
                  initialBrandFilter={brandFilterForPaints}
                  onClearInitialBrandFilter={() => setBrandFilterForPaints(null)}
                  initialPigmentFilter={pigmentFilterForPaints}
                  onClearInitialPigmentFilter={() => setPigmentFilterForPaints(null)}
              />
          ) : activeTab === 'brands' ? (
              <BrandsSection onViewBrandPaints={handleViewBrandPaints} />
          ) : (
              <PigmentsSection onViewPigmentPaints={handleViewPigmentPaints} />
          )}
        </main>
      </div>
  );
}

export default App;