import * as React from "react"
import { NavLink, Outlet, useLocation, useNavigate } from "react-router-dom"
import { ChevronLeft, ChevronRight, Moon, ShieldAlert } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { NativeSelect } from "@/shared/components/ui/field"
import { Avatar, EmptyState } from "@/shared/components/primitives"
import { moduleOfPath, roleDef, roleStore, ROLES } from "@/config/roles.config"
import { fmtDate } from "@/shared/lib/dates"
import { DEMO_TODAY } from "@/config/demo-clock.config"
import { navBadgeStore } from "@/config/nav-badges.config"

/**
 * HRM app shell: 48px header, sidebar by module and role (248px open / 64px collapsed), content.
 * Dropdown "View as role" exists only in the prototype, to view screens as each role.
 */
export function AppShell() {
  const loc = useLocation()
  const nav = useNavigate()
  const module = moduleOfPath(loc.pathname)
  const roles = roleStore.useStore()
  const role = roleDef(module, roles[module])
  const badges = navBadgeStore.useStore()
  const [collapsed, setCollapsed] = React.useState(() => window.innerWidth < 1024)
  const allowed = role.key === "hr" || role.nav.some((n) => (n.end ? loc.pathname === n.to : loc.pathname.startsWith(n.to.replace(/\/[A-Z]{3}-\d{4}-\d{3}$/, ""))))
  const groups = [...new Set(ROLES[module].map((r) => r.group))]

  return (
    <div className="grid h-screen grid-cols-[minmax(0,1fr)] grid-rows-[48px_minmax(0,1fr)] bg-bg2 text-fg1">
      <header className="flex min-w-0 items-center gap-2 border-b border-stroke2 bg-bg1 px-2 md:gap-4 md:px-4">
        <span className="text-[16px] font-semibold">HRM</span>
        <nav className="flex h-full gap-1" aria-label="Module">
          {(
            [
              ["onboarding", "Onboarding"],
              ["offboarding", "Offboarding"],
            ] as const
          ).map(([k, label]) => (
            <button
              key={k}
              type="button"
              onClick={() => nav(roleDef(k, roles[k]).nav[0].to)}
              aria-current={module === k ? "page" : undefined}
              className={cn("-mb-px border-b-2 border-transparent px-3 text-fg2 hover:text-fg1", module === k && "border-brand font-semibold text-fg1")}
            >
              {label}
            </button>
          ))}
        </nav>
        <span className="flex-1" />
        <span className="hrm-caption hidden md:inline">Today: {fmtDate(DEMO_TODAY)}</span>
        <label htmlFor="role" className="hrm-caption hidden whitespace-nowrap md:inline">
          View as role
        </label>
        <NativeSelect
          id="role"
          className="w-[260px] min-w-0 shrink"
          aria-label="View as role"
          value={role.key}
          onChange={(e) => {
            roleStore.set((r) => ({ ...r, [module]: e.target.value }))
            nav(roleDef(module, e.target.value).nav[0].to)
          }}
        >
          {groups.map((g) => (
            <optgroup key={g} label={g}>
              {ROLES[module]
                .filter((r) => r.group === g)
                .map((r) => (
                  <option key={r.key} value={r.key}>
                    {r.label} · {r.person}
                  </option>
                ))}
            </optgroup>
          ))}
        </NativeSelect>
        <Button variant="ghost" size="icon" aria-label="Switch between light and dark mode" onClick={() => document.documentElement.classList.toggle("dark")}>
          <Moon />
        </Button>
        <span className="hidden sm:block">
          <Avatar name={role.person} />
        </span>
      </header>

      <div className="grid min-h-0" style={{ gridTemplateColumns: `${collapsed ? 64 : 248}px minmax(0,1fr)` }}>
        <nav aria-label="Navigation" className="flex min-h-0 flex-col gap-0.5 overflow-y-auto border-r border-stroke2 bg-bg2 p-2">
          <button
            type="button"
            onClick={() => setCollapsed(!collapsed)}
            aria-expanded={!collapsed}
            title={collapsed ? "Expand menu" : "Collapse menu"}
            className="flex h-[36px] items-center gap-3 rounded-lg px-3 text-fg2 hover:bg-bg3"
          >
            {collapsed ? <ChevronRight className="size-5 shrink-0" /> : <ChevronLeft className="size-5 shrink-0" />}
            {!collapsed && <span>Collapse menu</span>}
          </button>
          {!collapsed && <div className="hrm-caption mt-2 px-3 pb-1 font-semibold">{module === "onboarding" ? "Onboarding" : "Offboarding"}</div>}
          {role.nav.map((n) => (
            <NavLink
              key={n.to}
              to={n.to}
              end={n.end}
              title={n.label}
              className={({ isActive }) =>
                cn(
                  "relative flex h-[36px] items-center gap-3 rounded-lg px-3 text-fg1 hover:bg-bg3",
                  isActive && "bg-brand-bg2 font-semibold text-brand-fg before:absolute before:top-2 before:bottom-2 before:left-0 before:w-[3px] before:rounded-full before:bg-brand hover:bg-brand-bg2",
                )
              }
            >
              <n.icon className="size-5 shrink-0" aria-hidden />
              {!collapsed && <span className="min-w-0 flex-1 truncate">{n.label}</span>}
              {!collapsed && !!badges[n.to] && (
                <span className="rounded-full bg-brand-bg2 px-2 text-[12px] leading-5 font-semibold text-brand-fg tabular-nums">
                  {badges[n.to]}
                  <span className="sr-only"> documents waiting</span>
                </span>
              )}
            </NavLink>
          ))}
        </nav>

        <main className="flex min-h-0 flex-col overflow-y-auto" id="main">
          {!collapsed && (
            <div className="hrm-caption flex flex-wrap gap-x-3 gap-y-0.5 border-b border-stroke2 bg-bg1 px-4 py-1.5">
              <span className="rounded-full bg-brand-bg2 px-2 font-semibold text-brand-fg">
                {role.label} · {role.person}
              </span>
              <span>
                <b className="text-fg2">Can see and do:</b> {role.see}
              </span>
              <span>
                <b className="text-fg2">Cannot:</b> {role.not}
              </span>
            </div>
          )}
          {allowed ? (
            <Outlet />
          ) : (
            <EmptyState icon={ShieldAlert} title="No permission">
              The role {role.label} cannot access this screen.{" "}
              <button type="button" className="text-sapphire-fg underline" onClick={() => nav(role.nav[0].to)}>
                Go to {role.nav[0].label}
              </button>
            </EmptyState>
          )}
        </main>
      </div>
    </div>
  )
}

