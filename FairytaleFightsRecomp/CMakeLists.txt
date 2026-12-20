# FairytaleFights - ReXGlue Recompiled Project
#
# The SDK package provides rexglue_project and the rexglue_setup_* functions.

cmake_minimum_required(VERSION 3.25)
project(FairytaleFights LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

if (REXSDK_DIR)
  add_subdirectory("${REXSDK_DIR}" rexglue-sdk)
else ()
  find_package(rexglue 0.15.0 REQUIRED CONFIG)
endif ()
rexglue_project(FairytaleFights OUTPUT_DIR generated/default)

# Host sources. src/main.cpp stays on the executable.
set(FAIRYTALEFIGHTS_HOST_SOURCES src/FairytaleFights_hooks.cpp src/PlayerOverlay.cpp)

# OBJECT and never STATIC, an archive drops the REX_EXPORT symbols.
add_library(FairytaleFights_common OBJECT ${FAIRYTALEFIGHTS_HOST_SOURCES})
rexglue_setup_host_library(FairytaleFights_common)

if (WIN32)
  add_executable(FairytaleFights WIN32 src/main.cpp)
else ()
  add_executable(FairytaleFights src/main.cpp)
endif ()

rexglue_setup_target(FairytaleFights)
target_link_libraries(FairytaleFights PRIVATE FairytaleFights_common)
if (WIN32)
  target_link_libraries(FairytaleFights PRIVATE winmm)
endif ()
