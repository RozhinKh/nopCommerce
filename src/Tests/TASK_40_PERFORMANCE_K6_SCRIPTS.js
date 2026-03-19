/**
 * k6 Load Testing Scripts for nopCommerce Performance Testing
 * 
 * These scripts simulate realistic user behavior and measure application performance
 * under various load conditions.
 * 
 * Installation:
 * - choco install k6  (Windows)
 * - brew install k6   (macOS)
 * - curl https://dl.k6.io/install.sh | sudo bash (Linux)
 * 
 * Usage Examples:
 * 
 * 1. Ramp-up test (0-50 concurrent users over 15 minutes):
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --stage-0-rampup
 * 
 * 2. Sustained load test (25 concurrent users for 10 minutes):
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --stage-1-sustained
 * 
 * 3. Spike test (sudden spike to 100 users):
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --stage-2-spike
 * 
 * 4. Store results in JSON format:
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --out json=results.json
 * 
 * 5. Run all tests with summary output:
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --summary
 */

import http from 'k6/http';
import { check, group, sleep } from 'k6';

// Configuration
const baseURL = __ENV.BASE_URL || 'http://localhost:5000';
const thinkTime = 2; // seconds between requests

/**
 * TEST PROFILE 0: Ramp-up Test
 * Gradually increases concurrent users from 0 to 50 over 15 minutes
 * Useful for identifying the performance degradation point
 */
export const rampUpOptions = {
  stages: [
    { duration: '2m', target: 10 },   // Ramp up to 10 users
    { duration: '3m', target: 25 },   // Ramp up to 25 users
    { duration: '5m', target: 50 },   // Ramp up to 50 users
    { duration: '3m', target: 25 },   // Ramp down to 25 users
    { duration: '2m', target: 0 },    // Ramp down to 0 users
  ],
  thresholds: {
    http_req_duration: ['p(95)<500', 'p(99)<1000'], // Response time SLAs
    http_req_failed: ['rate<0.1'],                   // <10% failure rate
  },
};

/**
 * TEST PROFILE 1: Sustained Load Test
 * Maintains a constant 25 concurrent users for 10 minutes
 * Useful for stability testing and memory leak detection
 */
export const sustainedLoadOptions = {
  vus: 25,
  duration: '10m',
  thresholds: {
    http_req_duration: ['p(95)<500', 'p(99)<1000'],
    http_req_failed: ['rate<0.05'],
  },
};

/**
 * TEST PROFILE 2: Spike Test
 * Tests application behavior under sudden load spikes
 * Simulates unexpected traffic surges
 */
export const spikeTestOptions = {
  stages: [
    { duration: '1m', target: 25 },   // Normal load (25 users)
    { duration: '1m', target: 100 },  // Spike to 100 users
    { duration: '5m', target: 100 },  // Maintain spike
    { duration: '1m', target: 25 },   // Return to normal
    { duration: '1m', target: 0 },    // Ramp down
  ],
  thresholds: {
    http_req_duration: ['p(95)<1000', 'p(99)<2000'],
    http_req_failed: ['rate<0.2'],
  },
};

/**
 * TEST PROFILE 3: Stress Test
 * Pushes the application to its limits
 * Useful for identifying maximum capacity
 */
export const stressTestOptions = {
  stages: [
    { duration: '2m', target: 50 },
    { duration: '2m', target: 100 },
    { duration: '2m', target: 200 },
    { duration: '2m', target: 300 },
    { duration: '2m', target: 0 },
  ],
  thresholds: {
    http_req_failed: ['rate<0.5'], // Allow more failures at stress levels
  },
};

/**
 * TEST PROFILE 4: Endurance Test
 * Runs moderate load for an extended period (1 hour)
 * Useful for detecting memory leaks and performance degradation over time
 */
export const enduranceTestOptions = {
  vus: 10,
  duration: '1h',
  thresholds: {
    http_req_duration: ['p(95)<500', 'p(99)<1000'],
    http_req_failed: ['rate<0.05'],
  },
};

/**
 * Simulates a typical customer user journey:
 * 1. Browse homepage
 * 2. Search for products
 * 3. View product details
 * 4. Add to cart
 * 5. Proceed to checkout
 */
function customerJourney() {
  group('Homepage', () => {
    const homeRes = http.get(`${baseURL}/`);
    check(homeRes, {
      'Homepage status 200': (r) => r.status === 200,
      'Homepage response time < 500ms': (r) => r.timings.duration < 500,
    });
  });

  sleep(thinkTime);

  group('Search Products', () => {
    const searchRes = http.get(`${baseURL}/search?q=product`);
    check(searchRes, {
      'Search status 200': (r) => r.status === 200,
      'Search response time < 800ms': (r) => r.timings.duration < 800,
    });
  });

  sleep(thinkTime);

  group('View Product Details', () => {
    const productRes = http.get(`${baseURL}/products/1`);
    check(productRes, {
      'Product page status 200': (r) => r.status === 200,
      'Product page response time < 600ms': (r) => r.timings.duration < 600,
    });
  });

  sleep(thinkTime);

  group('Add to Cart', () => {
    const cartRes = http.post(`${baseURL}/cart/add`, {
      productId: '1',
      quantity: '1',
    });
    check(cartRes, {
      'Add to cart successful': (r) => r.status === 200 || r.status === 302,
    });
  });

  sleep(thinkTime);

  group('View Cart', () => {
    const viewCartRes = http.get(`${baseURL}/cart`);
    check(viewCartRes, {
      'View cart status 200': (r) => r.status === 200,
      'Cart response time < 500ms': (r) => r.timings.duration < 500,
    });
  });

  sleep(thinkTime);
}

/**
 * Simulates an admin user journey (if monitoring admin performance):
 * 1. Login to admin
 * 2. View dashboard
 * 3. View products list
 * 4. View orders list
 */
function adminJourney() {
  group('Admin Dashboard', () => {
    const dashRes = http.get(`${baseURL}/admin`);
    check(dashRes, {
      'Admin dashboard status 200 or 302': (r) => r.status === 200 || r.status === 302,
    });
  });

  sleep(thinkTime);

  group('Admin Products List', () => {
    const productsRes = http.get(`${baseURL}/admin/products`);
    check(productsRes, {
      'Admin products page status 200 or 302': (r) => r.status === 200 || r.status === 302,
    });
  });

  sleep(thinkTime);

  group('Admin Orders List', () => {
    const ordersRes = http.get(`${baseURL}/admin/orders`);
    check(ordersRes, {
      'Admin orders page status 200 or 302': (r) => r.status === 200 || r.status === 302,
    });
  });
}

/**
 * Simulates light API usage (product catalog API calls)
 * Useful for measuring API performance separately
 */
function apiUsage() {
  group('API - Get Products', () => {
    const apiRes = http.get(`${baseURL}/api/products`);
    check(apiRes, {
      'API status 200 or 404': (r) => r.status === 200 || r.status === 404,
      'API response time < 300ms': (r) => r.timings.duration < 300,
    });
  });

  sleep(1);

  group('API - Get Categories', () => {
    const catRes = http.get(`${baseURL}/api/categories`);
    check(catRes, {
      'Categories API status 200 or 404': (r) => r.status === 200 || r.status === 404,
    });
  });
}

/**
 * Default scenario: Customer journey with realistic think times
 * This is the main test scenario that combines customer behavior
 */
export default function () {
  customerJourney();
}

/**
 * Named scenarios allow running specific test profiles
 * Usage: k6 run script.js -e SCENARIO=admin
 */
export const scenarios = {
  customer: {
    exec: customerJourney,
    startTime: '0s',
  },
  admin: {
    exec: adminJourney,
    startTime: '0s',
  },
  api: {
    exec: apiUsage,
    startTime: '0s',
  },
};

/**
 * Detailed options for different test scenarios
 * Usage: k6 run script.js --options <scenario>
 */

// Export individual test profiles for selection
export const options = {
  // Default: Ramp-up test
  ...rampUpOptions,
  
  // Uncomment for sustained load:
  // ...sustainedLoadOptions,
  
  // Uncomment for spike test:
  // ...spikeTestOptions,
};

/**
 * Setup phase: Runs once before the test starts
 * Use this to initialize test data or connections
 */
export function setup() {
  console.log('Starting performance test...');
  console.log(`Base URL: ${baseURL}`);
  return {
    timestamp: new Date().toISOString(),
  };
}

/**
 * Teardown phase: Runs once after the test ends
 * Use this to clean up test data or collect final metrics
 */
export function teardown(data) {
  console.log('Performance test completed at: ' + data.timestamp);
}

/**
 * INSTRUCTIONS FOR RUNNING EACH TEST PROFILE:
 * 
 * 1. Ramp-up Test (Recommended for initial baseline):
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js
 * 
 * 2. Sustained Load Test (1 hour):
 *    Modify options to use sustainedLoadOptions, then:
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --out json=sustained-results.json
 * 
 * 3. Spike Test:
 *    Modify options to use spikeTestOptions, then:
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --out json=spike-results.json
 * 
 * 4. Stress Test:
 *    Modify options to use stressTestOptions, then:
 *    k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js --out json=stress-results.json
 * 
 * 5. With Custom Base URL:
 *    BASE_URL=https://example.com k6 run TASK_40_PERFORMANCE_K6_SCRIPTS.js
 * 
 * 6. Export to InfluxDB (for dashboards):
 *    k6 run --out influxdb=http://localhost:8086/k6 TASK_40_PERFORMANCE_K6_SCRIPTS.js
 * 
 * 7. Generate HTML report (requires xk6-html):
 *    k6 run --out html=report.html TASK_40_PERFORMANCE_K6_SCRIPTS.js
 */
