const withFlowbiteReact = require("flowbite-react/plugin/nextjs");

/** @type {import('next').NextConfig} */
const nextConfig = {
  logging: {
    fetches: true,
  },
  images: {
    domains: ["localhost", "cdn.pixabay.com"],
  },
};

module.exports = withFlowbiteReact(nextConfig);
