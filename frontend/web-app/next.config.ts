import type { NextConfig } from "next";
import withFlowbiteReact from "flowbite-react/plugin/nextjs";

const nextConfig: NextConfig = {
  output: "standalone",
  logging: {
    fetches: { fullUrl: true },
  },
  images: {
    domains: ["localhost", "cdn.pixabay.com"],
  },
};

export default withFlowbiteReact(nextConfig);
