/** @type {import('next').NextConfig} */
const nextConfig = {
  logging: {
    fetches: true,
  },
  images: {
    domains: ["localhost", "cdn.pixabay.com"],
  },
};

module.exports = nextConfig;
